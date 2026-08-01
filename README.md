# Magazin — Aplicatie desktop de gestiune (C#, WinForms)

Aplicatie desktop (WinForms, .NET 8) pentru gestionarea unui mic magazin:
catalog de produse alimentare/nealimentare, cos de cumparaturi, facturare in
PDF, conturi de utilizator si generare/scanare de coduri de bare.

## Screenshot-uri

![Ecran de login](docs/screenshots/login.png)
![Lista de produse](docs/screenshots/produse.png)
![Cos de cumparaturi](docs/screenshots/cos.png)
![Generare cod de bare](docs/screenshots/cod-bare.png)

## Functionalitati

- **Autentificare**: login cu cont existent sau creare cont nou (rol
  implicit "user"); admin-ul are drepturi suplimentare de gestiune produse.
- **Catalog de produse**: produse alimentare si nealimentare, fiecare cu
  cantitate in stoc si valabilitate/garantie proprie.
- **Lista initiala de produse**: la prima pornire se adauga automat cateva
  produse exemplu. Acestea se adauga o singura data in viata bazei de date
  (chiar daca le stergi ulterior pe toate, nu se mai reintroduc).
- **Cos de cumparaturi**: adaugare si eliminare produse, cu limitare
  automata la stocul real disponibil (tine cont si de ce ai deja in cos).
- **Finalizare comanda**: la plasarea comenzii, stocul din baza de date
  scade cu cantitatea comandata; produsele care raman fara stoc (cantitate
  0) sunt eliminate automat din lista.
- **Factura PDF**: se poate salva o factura in format PDF pentru comanda
  curenta.
- **Cont de administrator**: poate adauga si sterge produse din catalog.
- **Cod de bare**: generare si salvare cod de bare (EAN-8 sau EAN-13)
  pentru un produs selectat; scanare/citire a unei imagini importate.
- **Iesire din cont**: revine la ecranul de login fara sa inchida
  aplicatia; avertizeaza daca mai ai produse necomandate in cos.

## Limitare cunoscuta: scanarea codurilor EAN-13

Codurile EAN-13 pot fi **generate si salvate** ca imagine (tab "Produse" ->
alege produsul -> "EAN-13" -> "Salveaza"), insa **scanarea/citirea lor
inapoi din tab-ul "Cod bare" nu functioneaza corect** in acest moment.

Scanarea functioneaza fiabil doar pentru coduri **EAN-8**: genereaza-le,
salveaza-le din tab-ul "Produse", apoi importa-le si scaneaza-le din tab-ul
"Cod bare".

## Stack tehnic

- C# / .NET 8 (`net8.0-windows`), WinForms (`UseWindowsForms`)
- Proiect Visual Studio (`.sln` / `.csproj`)
- Baza de date: SQL Server, acces prin `System.Data.SqlClient`; schema
  (`users`, `produse`, `app_settings`) creata automat la prima pornire
- Generare PDF: `itext` / `itext7` (facturi)
- Cod de bare: encodare/decodare EAN-8 si EAN-13 scrisa manual (fara
  librarie externa), randata direct pe un `PictureBox`

## Rulare locala

1. Deschide `WinFormsApp1.sln` in Visual Studio 2022 (necesita .NET 8 SDK
   si componenta de dezvoltare desktop .NET).
2. Asigura-te ca ai un server SQL Server local accesibil (vezi mai jos).
3. Build & Run (F5). La prima pornire se creeaza automat baza de date,
   tabelele, produsele exemplu si un cont implicit de administrator.

### Configurare baza de date

Aplicatia se conecteaza implicit la un server SQL Server local:

```
Data Source=localhost\SQLEXPRESS;Initial Catalog=test;Integrated Security=True;Encrypt=False
```

Pentru a folosi alt server, modifica valorile `MasterConnectionString` si
`ConnectionString` din `DbInitializer.cs`.

## Decizii tehnice de retinut

- **Seed-ul de produse foloseste un flag persistent** (`app_settings`), nu
  numarul curent de produse din tabel — altfel, stergerea manuala a tuturor
  produselor ar declansa din nou adaugarea listei exemplu la urmatoarea
  pornire.
- **Stocul din cos e verificat contra stocului real - ce e deja in cos**,
  atat la populare dropdown-ului de cantitate, cat si defensiv la click pe
  "Adauga in cos" — previne adaugarea unei cantitati mai mari decat exista
  in stoc.
- **La finalizarea comenzii, produsele ramase cu cantitate 0 sunt sterse**
  din tabelul `produse` (nu doar actualizate la 0), intr-un singur
  `UPDATE` + `DELETE` batched pe acelasi cod de produs.
- **Contul creat din "Creeaza cont nou" primeste mereu rolul "user"**,
  indiferent de ce s-ar trimite din formular — rolul nu e un camp editabil
  in UI, e fortat direct in interogarea SQL.
- **Generarea codurilor de bare deseneaza bare direct pe un `PictureBox`**
  (fara librarie externa), iar salvarea foloseste `DrawToBitmap` pe acel
  control — orice decoratie vizuala adaugata pe controlul respectiv
  (bordura, padding) se salveaza si ea in imagine si poate desincroniza
  citirea ulterioara, care presupune pixeli aliniati exact la (0,0).
- **Logout vs. inchiderea aplicatiei**: fereastra principala (`Form1`) e
  ascunsa, nu inchisa, la login; `Form2` seteaza un flag `LoggedOut` inainte
  sa se inchida singura la logout, ca `Form1` sa stie sa se redeschida in
  loc sa inchida toata aplicatia (comportament diferit fata de inchiderea
  directa a ferestrei principale, care chiar opreste aplicatia).

## Structura proiectului

```
PROIECT C#/
  README.md
  WinFormsApp1/
    WinFormsApp1.sln                 -> solutia Visual Studio
    WinFormsApp1/
      Program.cs                     -> Main() -> porneste Form1
      Form1.cs / Form1.Designer.cs   -> ecranul de login
      RegisterForm.cs                -> creare cont nou (rol "user")
      Form2.cs / Form2.Designer.cs   -> fereastra principala: produse,
                                         cos de cumparaturi, cod de bare
      AddProductForm.cs              -> adaugare produs nou (admin)
      DbInitializer.cs               -> creare baza de date/tabele + seed
      Stocuri.cs                     -> citire/actualizare stoc din DB
      Produse.cs                     -> Produs, Produs_alimentar,
                                         Produs_nealimentar, cod_bare
                                         (encodare/decodare EAN-8/EAN-13)
      User.cs                        -> Client (userul logat + cosul lui)
      Factura.cs                     -> generare factura PDF (iText)
      WinFormsApp1.csproj(.user)     -> configurarea proiectului
```