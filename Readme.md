# Wymagania

-  Visual studio 2026
- .Net 10.0
- Microsoft SQL Server Express
- Paczki NuGet:
	 - Microsoft.AspNetCore.Identity.EntityFrameworkCore 10.0.16
	 - Microsoft.AspNetCore.Identity.UI 10.0.16
	 - Microsoft.EntityFrameworkCore.Design 10.0.16
	 - Microsoft.EntityFrameworkCore.SqlServer 10.0.16
	 - Microsoft.EntityFrameworkCore.Tools 10.0.16
# Instalacja

Aby uruchomić projekt, wykonaj poniższe kroki:
1. Otwórz projekt w Visual Studio.
2. Zainstaluj wymagane paczki NuGet.
3. Zmień Connection String w SklepInternetowy/appsettings.json dostosowując go do konfiguracji Microsoft SQL Server Express, np:  `"Server=(localdb)\\mssqllocaldb;Database=SklepInternetowy;Trusted_Connection=True;MultipleActiveResultSets=true"`
4. Wykonaj polecenia w konsoli poleceń NuGet:

```
Add-Migration Initial
Update-Database
```

5. Uruchom aplikacje w Visual Studio.
# Konto administratora

W bazie znajduję się utworzone konto administratora.
Dane logowania:

| Pole  | Wartość        |
| ----- | -------------- |
| Email | admin@sklep.pl |
| Hasło | Admin123!      |
# Opis działania

Aplikacja umożliwia różne funkcjonalności zależne od roli i stanu zalogowania użytkownika.
#### Użytkownik
- Przeglądanie produktów.
#### Zalogowany użytkownik
- Przeglądanie produktów.
- Dodawanie produktów do koszyka.
- Składanie zamówień na podstawie koszyka.
- Przeglądanie własnych zamówień.
#### Admin
- Dodawanie nowych produktów.
- Edytowanie produktów.
- Zarządzanie zamówieniami.