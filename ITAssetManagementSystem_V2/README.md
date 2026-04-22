# IT Asset Management System

Desktop aplikacija za evidenciju IT opreme i zaduženja uposlenika, razvijena u C# koristeći WPF, Entity Framework Core i SQLite.

## Opis projekta

IT Asset Management System je desktop aplikacija namijenjena IT odjelima za upravljanje korisnicima, opremom, zaduženjima i historijom korištenja opreme.

Aplikacija omogućava:
- prijavu korisnika u sistem
- odvajanje pristupa po ulogama (`Admin` i `User`)
- pregled i upravljanje korisnicima
- pregled i upravljanje IT opremom
- zaduženje i razduženje opreme
- historiju zaduženja
- prikaz opreme po korisniku
- bulk import korisnika i opreme iz Excel fajlova
- export korisnika, opreme i historije u CSV
- soft delete i reaktivaciju opreme
- hashovanje lozinki radi sigurnijeg čuvanja podataka

## Tehnologije

- C#
- .NET
- WPF
- Entity Framework Core
- SQLite
- ClosedXML

## Glavne funkcionalnosti

### Autentikacija i role management
- login forma
- `Admin` i `User` role logika
- admin vidi sve funkcionalnosti
- user vidi samo svoju opremu

### Upravljanje korisnicima
- pregled svih korisnika
- dodavanje korisnika
- ažuriranje korisnika
- deaktivacija korisnika
- pretraga korisnika
- bulk import korisnika iz Excel-a
- export korisnika u CSV

### Upravljanje opremom
- pregled opreme
- dodavanje opreme
- ažuriranje opreme
- soft delete opreme
- prikaz deaktivirane opreme
- reaktivacija opreme
- pretraga i filter opreme
- bulk import opreme iz Excel-a
- export opreme u CSV

### Zaduženja
- dodjela opreme korisnicima
- razduženje opreme
- automatska promjena statusa opreme
- pregled aktivnih zaduženja
- historija svih zaduženja
- filter i pretraga historije
- export historije u CSV

### Sigurnost
- lozinke se čuvaju kao hash vrijednosti
- login provjerava hash lozinke
- plain text password se ne čuva u bazi nakon uvođenja hash logike

## Modeli

### User
- Id
- FullName
- Username
- Password
- Role
- Department
- IsActive

### Equipment
- Id
- AssetTag
- Name
- Category
- Brand
- Model
- SerialNumber
- QRCode
- Status
- IsActive

### Assignment
- Id
- UserId
- EquipmentId
- AssignedDate
- ReturnedDate
- IsActive
- Note

## Pravila sistema

- oprema se može zadužiti samo ako je status `Available`
- kad se oprema zaduži:
  - kreira se `Assignment`
  - status opreme ide na `Assigned`
- kad se oprema razduži:
  - assignment se zatvara
  - status opreme ide na `Available`
- admin vidi sve korisnike i svu opremu
- obični user vidi samo svoju opremu
- soft delete opreme ne briše historiju iz baze
- deaktivirana oprema se može ponovo reaktivirati

## Struktura aplikacije

### Glavne stranice
- `LoginPage`
- `AdminDashboardPage`
- `UserDashboardPage`
- `UsersPage`
- `EquipmentPage`
- `AssignmentPage`
- `ReturnPage`
- `MyEquipmentPage`
- `AssignmentHistoryPage`

### Glavni folderi
- `Models`
- `Data`
- `Views`
- `Helpers`
- `Assets`

## Pokretanje projekta

### Preduvjeti
Potrebno je imati instalirano:
- Visual Studio
- .NET SDK
- NuGet pakete koji se koriste u projektu

### Koraci
1. Otvoriti solution u Visual Studio
2. Restore NuGet pakete
3. Pokrenuti aplikaciju
4. Baza će se automatski kreirati pri prvom pokretanju

## Default admin korisnik

Ako se baza kreira iznova, aplikacija automatski seed-a admin korisnika:

- **Username:** `admin`
- **Password:** `admin123`

## Excel import format

### Import korisnika
Excel kolone treba da budu:

- FullName
- Username
- Password
- Role
- Department
- IsActive

### Import opreme
Excel kolone treba da budu:

- AssetTag
- Name
- Category
- Brand
- Model
- SerialNumber
- QRCode
- Status

## CSV export

Aplikacija podržava export u CSV za:
- korisnike
- opremu
- historiju zaduženja

CSV fajlovi se mogu otvoriti u Excelu.

## Napomena o bazi

Aplikacija koristi SQLite bazu.

Pri određenim izmjenama modela, ako se koristi `EnsureCreated()` bez migracija, može biti potrebno obrisati postojeći `.db` fajl i pustiti aplikaciju da ga ponovo kreira.

## Moguća buduća poboljšanja

- generisanje QR kodova za opremu
- upload slika opreme
- dashboard statistike
- napredniji role management
- audit log aktivnosti
- export u pravi Excel `.xlsx`
- instalacioni paket za aplikaciju
- napredniji password policy
- reset password funkcionalnost
- email notifikacije
- pagination i napredni filteri

## Screenshots

### Login Page
![Login Page](screenshots/Login.jpg)

### Admin Dashboard
![Admin Dashboard](screenshots/AdminHome.jpg)

### Users Management
![Users Management](screenshots/Admin_UsersView.jpg)

### Equipment Management
![Equipment Management](screenshots/Admin_EquipmentView.jpg)

### Active Assigned Equipment
![Active Assigned Equipment](screenshots/Admin_ActiveAssignedEq.jpg)

### Returned Equipment List
![Returned Equipment List](screenshots/Admin_ReturnedEquipmentList.jpg)

### Assignment History
![Assignment History](screenshots/Admin_AssignmentHistoryEq.jpg)

## Autor

Projekat razvijen kao portfolio i praktični desktop sistem za evidenciju IT opreme (Fejsal Shakur).