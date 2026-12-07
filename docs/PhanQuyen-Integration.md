# Login & Role-based Access Integration Guide (Kiệt)

The application now opens **FormDangNhap** (login) first. Only after a successful login does it open `Form1` / the Home screen.
The logged-in user is available everywhere through `RapPhim.Services.PhienDangNhap`.

## Roles (column `NhanVien.VaiTro`)
| Value | Permissions |
|---|---|
| `QuanLy` (Manager) | Schedule Showtime, View Schedule List, Statistics, Employee Management, Ticket Sales |
| `NhanVien` (Staff) | Ticket Sales only |

Status (`NhanVien.TrangThai`): `HoatDong` = can log in, `Khoa` = locked (login blocked).

## Sample accounts (from RapPhim_Database.sql)
`admin / admin123` (Manager), `staff1 / 123456` and `staff2 / 123456` (Staff).
Passwords are hashed with SHA256 automatically on each account's first successful login. If the SQL script is re-run, the sample accounts go back to plain text but can still log in.
Anyone who reads the `MatKhau` column directly in their own code: please tell Kiệt.

Without SQL Server (JSON fallback mode) the login uses demo accounts that mirror the sample data, including the same employee ids: `admin/admin123` (MaNhanVien 1), `staff1/123456` (2), `staff2/123456` (3).

## Nguyên — Home screen: show/hide buttons by role
```csharp
using RapPhim.Services;

// When the Home screen loads:
lblWelcome.Text = $"Welcome, {PhienDangNhap.HoTen}";
btnScheduleShowtime.Visible = PhienDangNhap.LaQuanLy;
btnViewScheduleList.Visible = PhienDangNhap.LaQuanLy;
btnStatistics.Visible       = PhienDangNhap.LaQuanLy;
btnEmployees.Visible        = PhienDangNhap.LaQuanLy;
// btnSellTicket: visible to everyone

// Open Employee Management:
using (var f = new FormQuanLyNhanVien()) { f.ShowDialog(this); }

// Log out:
PhienDangNhap.DangXuat();
Application.Restart();
```

## Hùng — extra guard on the schedule forms (recommended)
In case a form is opened some other way, add this at the start of `FormXepLich` / `FormDanhSachLich` (e.g. in the `Load` event):
```csharp
if (!PhienDangNhap.YeuCauQuanLy(this)) { BeginInvoke(new Action(Close)); return; }
```

## Khôi — record which employee sold the tickets / issued the invoice
```csharp
int maNhanVien = PhienDangNhap.MaNhanVien;   // use for HoaDon.MaNhanVien (also valid in demo mode: 1 = admin, 2 = staff1, 3 = staff2)
```
