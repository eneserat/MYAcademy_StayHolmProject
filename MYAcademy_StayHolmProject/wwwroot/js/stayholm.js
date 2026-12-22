
        (() => {
            "use strict";
            const $ = (s, el = document) => el.querySelector(s);
            const $$ = (s, el = document) => [...el.querySelectorAll(s)];

            const header = $("#siteHeader");
            if (header) {
                const syncHeader = () => header.classList.toggle("is-solid", window.scrollY > 24);
                syncHeader();
                window.addEventListener("scroll", syncHeader, { passive: true });
            }

            const closeMenus = (except) => $$("[data-menu].is-open").forEach((m) => {
                if (m === except) return;
                m.classList.remove("is-open");
                const b = $(".menu__btn", m);
                if (b) b.setAttribute("aria-expanded", "false");
            });
            $$("[data-menu]").forEach((menu) => {
                const btn = $(".menu__btn", menu);
                if (!btn) return;
                btn.addEventListener("click", (e) => {
                    e.stopPropagation();
                    const open = !menu.classList.contains("is-open");
                    closeMenus(menu);
                    menu.classList.toggle("is-open", open);
                    btn.setAttribute("aria-expanded", String(open));
                });
            });

            const drawer = $("#navDrawer"), burger = $("#navBurger");
            const setDrawer = (open) => {
                if (!drawer || !burger) return;
                drawer.classList.toggle("is-open", open);
                drawer.setAttribute("aria-hidden", String(!open));
                burger.setAttribute("aria-expanded", String(open));
                document.body.classList.toggle("is-locked", open);
                if (open) $(".drawer__link", drawer)?.focus();
                else burger.focus({ preventScroll: true });
            };
            burger?.addEventListener("click", () => setDrawer(true));
            $$("[data-drawer-close]").forEach((el) => el.addEventListener("click", () => setDrawer(false)));
            window.matchMedia("(min-width: 1081px)").addEventListener("change", (e) => { if (e.matches && drawer?.classList.contains("is-open")) setDrawer(false); });

            const LANGS = { tr: { short: "TR", long: "Türkçe" }, en: { short: "EN", long: "English" } };
            let lang = "tr";
            const setLang = (code) => {
                lang = code;
                document.documentElement.lang = code;
                $$("[data-lang]").forEach((b) => {
                    const on = b.dataset.lang === code;
                    if (b.hasAttribute("aria-checked")) b.setAttribute("aria-checked", String(on));
                    if (b.hasAttribute("aria-pressed")) b.setAttribute("aria-pressed", String(on));
                });
                $$("[data-lang-label]").forEach((l) => { l.textContent = l.closest(".menu__btn") ? LANGS[code].short : LANGS[code].long; });
                closeMenus();
            };
            $$("[data-lang]").forEach((b) => b.addEventListener("click", () => setLang(b.dataset.lang)));
            $("[data-lang-cycle]")?.addEventListener("click", () => setLang(lang === "tr" ? "en" : "tr"));

            const updateFavCount = (delta) => {
                $$("[data-fav-count]").forEach((c) => {
                    const n = Math.max(0, (parseInt(c.textContent, 10) || 0) + delta);
                    c.textContent = n;
                    c.dataset.empty = String(n === 0);
                });
            };
            $$(".stay__fav").forEach((btn) => {
                btn.addEventListener("click", () => {
                    const on = btn.getAttribute("aria-pressed") !== "true";
                    btn.setAttribute("aria-pressed", String(on));
                    btn.setAttribute("aria-label", btn.getAttribute("aria-label").replace(on ? "favorilere ekle" : "favorilerden çıkar", on ? "favorilerden çıkar" : "favorilere ekle"));
                    btn.classList.remove("is-pop");
                    void btn.offsetWidth;
                    if (on) btn.classList.add("is-pop");
                    updateFavCount(on ? 1 : -1);
                });
            });

            const checkIn = $("#checkIn"), checkOut = $("#checkOut");
            if (checkIn && checkOut) {
                const iso = (d) => new Date(d.getTime() - d.getTimezoneOffset() * 60000).toISOString().slice(0, 10);
                const today = new Date();
                checkIn.min = iso(today);
                checkOut.min = iso(new Date(today.getTime() + 86400000));
                checkIn.addEventListener("change", () => {
                    if (!checkIn.value) return;
                    const next = new Date(checkIn.value + "T00:00:00");
                    next.setDate(next.getDate() + 1);
                    checkOut.min = iso(next);
                    if (!checkOut.value || checkOut.value <= checkIn.value) checkOut.value = iso(next);
                });
            }

            const guestToggle = $("#guestToggle"), guestPop = $("#guestPop"), guestField = $("#guestField");
            const guests = { adults: 2, children: 0, pets: 0 };
            const syncGuests = () => {
                const parts = [`${guests.adults} yetişkin`];
                if (guests.children) parts.push(`${guests.children} çocuk`);
                if (guests.pets) parts.push(`${guests.pets} evcil hayvan`);
                $("#guestSummary").textContent = parts.join(", ");
                $("#guestTotal").value = guests.adults + guests.children;
                $$(".stepper[data-guest]").forEach((s) => {
                    const v = guests[s.dataset.guest];
                    $("output", s).textContent = v;
                    $('[data-step="-1"]', s).disabled = v <= Number(s.dataset.min);
                    $('[data-step="1"]', s).disabled = v >= Number(s.dataset.max);
                });
            };
            const setGuestPop = (open) => {
                if (!guestPop || !guestToggle) return;
                guestPop.hidden = !open;
                guestToggle.setAttribute("aria-expanded", String(open));
            };
            if (guestToggle && guestPop) {
                guestToggle.addEventListener("click", (e) => { e.stopPropagation(); setGuestPop(guestPop.hidden); });
                guestPop.addEventListener("click", (e) => {
                    e.stopPropagation();
                    const b = e.target.closest("[data-step]");
                    if (!b) return;
                    const s = b.closest(".stepper");
                    const key = s.dataset.guest;
                    guests[key] = Math.min(Number(s.dataset.max), Math.max(Number(s.dataset.min), guests[key] + Number(b.dataset.step)));
                    syncGuests();
                });
                syncGuests();
            }

            $$("[data-scroll]").forEach((btn) => {
                const sc = document.getElementById(btn.getAttribute("aria-controls"));
                if (!sc) return;
                const sync = () => {
                    const max = sc.scrollWidth - sc.clientWidth - 2;
                    $$(`[aria-controls="${sc.id}"]`).forEach((b) => { b.disabled = b.dataset.scroll === "-1" ? sc.scrollLeft <= 2 : sc.scrollLeft >= max; });
                };
                btn.addEventListener("click", () => sc.scrollBy({ left: Number(btn.dataset.scroll) * sc.clientWidth * .8, behavior: "smooth" }));
                sc.addEventListener("scroll", sync, { passive: true });
                window.addEventListener("resize", sync);
                sync();
            });

            document.addEventListener("click", (e) => {
                if (!e.target.closest("[data-menu]")) closeMenus();
                if (guestField && !guestField.contains(e.target)) setGuestPop(false);
            });
            document.addEventListener("keydown", (e) => {
                if (e.key !== "Escape") return;
                closeMenus();
                setGuestPop(false);
                if (drawer?.classList.contains("is-open")) setDrawer(false);
            });

            $$("[data-auth-preview]").forEach((b) => b.addEventListener("click", () => {
                header.dataset.auth = b.dataset.authPreview;
                if (drawer) drawer.dataset.auth = b.dataset.authPreview;
                $$("[data-auth-preview]").forEach((x) => x.setAttribute("aria-pressed", String(x === b)));
                closeMenus();
            }));
        })();
 document.querySelectorAll(".hero-slider").forEach(slider => {
    const slides = slider.querySelectorAll(".hero-slide");

    if (slides.length <= 1) {
        slides[0]?.classList.add("active");
        return;
    }

    let currentIndex = 0;

    slides[currentIndex].classList.add("active");

    setInterval(() => {
        slides[currentIndex].classList.remove("active");

        currentIndex = (currentIndex + 1) % slides.length;

        slides[currentIndex].classList.add("active");
    }, 5000);
});