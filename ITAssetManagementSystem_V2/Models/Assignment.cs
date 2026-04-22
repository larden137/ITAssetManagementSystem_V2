namespace ITAssetManagementSystem_V2.Models
{
    public class Assignment
    {
        // glavni id zaduzenja u bazi
        public int Id { get; set; }

        // id korisnika kojem je oprema zaduzena
        public int UserId { get; set; }

        // id opreme koja je zaduzena
        public int EquipmentId { get; set; }

        // datum kada je oprema zaduzena
        public DateTime AssignedDate { get; set; } = DateTime.Now;

        // datum kada je oprema razduzena
        // nullable je jer oprema mozda jos nije vracena
        public DateTime? ReturnedDate { get; set; }

        // ako je true, zaduzenje je i dalje aktivno
        // ako je false, oprema je vracena
        public bool IsActive { get; set; } = true;

        // dodatna napomena uz zaduzenje
        public string Note { get; set; } = string.Empty;

        // veza prema User tabeli
        public User? User { get; set; }

        // veza prema Equipment tabeli
        public Equipment? Equipment { get; set; }
    }
}