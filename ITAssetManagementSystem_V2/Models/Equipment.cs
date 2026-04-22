namespace ITAssetManagementSystem_V2.Models
{
    public class Equipment
    {
        // glavni id opreme u bazi
        public int Id { get; set; }

        // jedinstvena oznaka opreme
        public string AssetTag { get; set; } = string.Empty;

        // naziv opreme, npr laptop ili monitor
        public string Name { get; set; } = string.Empty;

        // kategorija opreme, npr Laptop, Monitor, Printer
        public string Category { get; set; } = string.Empty;

        // brand proizvodjaca
        public string Brand { get; set; } = string.Empty;

        // model opreme
        public string Model { get; set; } = string.Empty;

        // serijski broj uredjaja
        public string SerialNumber { get; set; } = string.Empty;

        // polje za qr kod ako ga koristim u aplikaciji
        public string QRCode { get; set; } = string.Empty;

        // status opreme, npr Available, Assigned, Broken...
        public string Status { get; set; } = "Available";

        // ako je false, oprema je deaktivirana
        public bool IsActive { get; set; } = true;

        // lista svih zaduzenja koja su vezana za ovu opremu
        public List<Assignment> Assignments { get; set; } = new List<Assignment>();
    }
}