# TicariOtomasyon

## Project Overview

A Windows Forms desktop application for small-business commercial automation ("ticari otomasyon"): managing products, stock, customers, companies, employees, invoices, expenses, cash, banks and reports on a SQL Server database. The user interface is in Turkish.

## Features

Main window menu modules (from the application's forms):

- Products, stock and stock details
- Customers, companies and employees
- Invoices and invoice item details
- Expenses, cash ("Kasa") and banks
- Stock/product movements ("Hareketler")
- Notes and a phone/contact directory ("Rehber")
- Reports (ReportViewer / RDLC and charts)
- Settings and an admin login form (`FrmAdmin`; `Program.cs` currently starts the main window directly)
- Mail form that sends e-mail through `SmtpClient` (credentials are not configured in the repository and must be filled in code)
- Dashboard tabs that show news headlines read from an RSS feed and exchange rates read from the Central Bank of Turkey's daily XML

## Technologies Used

- C#, Windows Forms, .NET Framework 4.7.2
- ADO.NET (`System.Data.SqlClient`) and typed DataSet (`dbticariotomasyonDataSet`)
- SQL Server
- DevExpress WinForms 20.1 (commercial, licensed components)
- Microsoft ReportViewer for WinForms (`Report1.rdlc`)

## Project Structure

```
TicariOtomasyon.sln
TicariOtomasyon/
├── Formlar/            All application forms (stock, invoices, cash, mail, ...)
├── Form1.cs            Main window (ribbon menu), start-up form
├── Program.cs
├── sqlbaglantisi.cs    SQL Server connection helper
├── Report1.rdlc        Report definition
├── dbticariotomasyonDataSet.xsd
├── App.config
└── Properties/
oku.txt                 Short developer note
dbticariotomasyon.bak   SQL Server backup file (see Configuration)
```

## Installation

Requirements: Windows, Visual Studio with the .NET desktop development workload, SQL Server, and a valid DevExpress WinForms 20.1 installation/licence (the project references DevExpress assemblies and will not build without them).

1. Clone the repository.
2. Create a database named `dbticariotomasyon` on your SQL Server instance. A SQL Server backup (`dbticariotomasyon.bak`) is currently committed to the repository; it can be restored, but see the security note below. No schema script is provided.
3. Open `TicariOtomasyon.sln`, restore NuGet packages and build.

## Configuration

The connection string is set in `App.config` (and `sqlbaglantisi.cs`) and connects to `Data Source=.` (the local default SQL Server instance), database `dbticariotomasyon`, with Windows integrated security. Change it if your instance differs. No SQL credentials are stored in the repository.

The mail form needs an SMTP account configured in `Formlar/FrmMail.cs`. Do not commit real credentials.

> **Security note:** `dbticariotomasyon.bak` may contain personal data (for example phone numbers). Do not restore or publish real customer data from it.

## Usage

Run the project from Visual Studio (F5) and use the main window's menu to open each module. `FrmAdmin` checks accounts against the `tbladmin` table, but it is not opened from `Program.cs` in the current code.

## Screenshots

No screenshots are included yet.

## Testing

The project has no automated tests.

## Future Improvements

- Store hashed passwords instead of plain text.
- Move the SMTP settings out of source code.
- Provide a schema script instead of a database backup.
- Replace string-built SQL (e.g. in `FrmFaturaUrunDetay` and `FrmStokDetay`) with parameterized queries.
- Start the application through the login form.
- Add automated tests.

## License

No license has been specified for this repository.
