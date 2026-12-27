# SAHA Care Pharmacy — Smart Pharmacy Management System

An offline-first C# .NET WinForms desktop application backed by Microsoft SQL Server Express (`SmartPharmacyDB`), built to manage pharmacy inventory, sales, purchases, suppliers, batch recalls, and stock/expiry alerts.

## Features & Modules
- **Authentication & 2FA (Demo):** Role-based login (`admin` / `pharmacist`) with SHA-256 password hashing and Email OTP verification via `MailKit` (Gmail SMTP, STARTTLS port 587).
- **Dashboard (`DashboardForm`):** Live KPIs for total stock, low-stock items, near-expiry alerts, total sales, and a unified alerts grid.
- **Medicines & Inventory (`MedicineInventoryForm`):** Manage medicines, categories, batches, quantities, and expiry dates.
- **Sales & Billing (`SalesForm`):** Process customer sales and track payment methods.
- **Suppliers & Purchases (`SupplierManagementForm`, `PurchaseManagementForm`, `PurchaseHistoryReportForm`):** Manage suppliers and purchase history.
- **Batch Recall (`BatchRecallForm`):** Track recalled batches and affected customers.
- **Waste Prediction & Reports (`WastePredictionForm`, `ReportsForm`):** Identify near-expiry wastage risks and generate reports.

## Team Members
- **Ali Zain** — Database Design, Dashboard, Repo/Git Architecture, OTP Integration
- **Haseeb** — Medicine Inventory & Batch Recall Modules
- **Sohail** — Users, Suppliers & Purchases Modules
- **Ahmad** — Customers, Sales & Waste Prediction Modules

## Tech Stack
- **Language / Framework:** C# (.NET WinForms)
- **Database:** Microsoft SQL Server Express (`SmartPharmacyDB`)
- **Email / OTP:** `MailKit` (Gmail SMTP over STARTTLS port 587)
- **Version Control:** Git & GitHub

## Setup & Running Locally

### 1. Database Setup
1. Open SQL Server Management Studio (SSMS) and connect to your local instance (e.g., `localhost\SQLEXPRESS`).
2. Run the project's `.sql` script to create `SmartPharmacyDB`, all tables (including `OtpVerifications`), and starter seed data.
3. Default demo accounts (password for both is `1234`):
   - **Admin:** `admin`
   - **Pharmacist:** `pharmacist`

### 2. Environment Configuration (`.env`)
Create a `.env` file in the project root (do **not** commit real credentials to GitHub or include `.env` in submission ZIPs):

```env
PHARMACY_GMAIL=your-sender@gmail.com
PHARMACY_GMAIL_APP_PASSWORD=your-16-char-app-password