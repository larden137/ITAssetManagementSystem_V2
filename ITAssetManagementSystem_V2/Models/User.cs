namespace ITAssetManagementSystem_V2.Models
{
    public class User
    {
        // glavni id korisnika u bazi
        public int Id { get; set; }

        // puno ime i prezime korisnika
        public string FullName { get; set; } = string.Empty;

        // username koji korisnik koristi za prijavu
        public string Username { get; set; } = string.Empty;

        // ovdje se cuva hashovana lozinka
        public string Password { get; set; } = string.Empty;

        // uloga korisnika, npr Admin ili User
        public string Role { get; set; } = "User";

        // odjel u kojem korisnik radi
        public string Department { get; set; } = string.Empty;

        // ako je false, korisnik je deaktiviran
        public bool IsActive { get; set; } = true;

        // lista svih zaduzenja koja su vezana za ovog korisnika
        public List<Assignment> Assignments { get; set; } = new List<Assignment>();
    }
}