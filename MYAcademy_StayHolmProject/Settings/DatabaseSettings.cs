namespace MYAcademy_StayHolmProject.Settings
{
    public class DatabaseSettings
    {
        public string  ConnectionString { get; set; }
        public string  DatabaseName { get; set; }
        public string  CategoryCollectionName{ get; set; }
        public string  AppUserCollectionName     { get; set; }
        public string  HouseCollectionName{ get; set; }
        public string  ReservationCollectionName{ get; set; }
        public string  ReviewCollectionName{ get; set; }
        public string  HeroCollectionName{ get; set; }
        public string RegionCollectionName { get; set; }
        /* Burası MSSQL'DEKİ DB CONTEXT SINIFI MONGODB ' DE TABLOLAR COLLECTİON İLE ADLANDIRILIYOR*/
    }
}
