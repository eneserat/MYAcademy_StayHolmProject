using MYAcademy_StayHolmProject.Services.Abstract;
using MYAcademy_StayHolmProject.Services.Concrete;
using MYAcademy_StayHolmProject.Settings;

var builder = WebApplication.CreateBuilder(args);


builder.Services.Configure<DatabaseSettings>(
    builder.Configuration.GetSection("DatabaseSettingsKey"));


builder.Services.AddAutoMapper(typeof(Program));


builder.Services.AddScoped<ICategoryService, CategoryService>();
builder.Services.AddScoped<IReviewService, ReviewService>();
builder.Services.AddScoped<IReservationService, ReservationService>();
builder.Services.AddScoped<IHouseService, HouseService>();
builder.Services.AddScoped<IHeroService, HeroService>();
/* Bu Kod Satırı Bizim Yerimize New leme işlemini gerçekleştiriyor . Bu sayede biz new leme işlemini yapmıyoruz. */

builder.Services.AddControllersWithViews();

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();

app.UseAuthorization();

app.MapStaticAssets(); 

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Layout}/{action=Index}/{id?}")
    .WithStaticAssets();

app.Run();

