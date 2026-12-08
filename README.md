# TimbangCrop

Aplikasi desktop untuk mengelola penerimaan dan penimbangan hasil panen. TimbangCrop mencatat Surat Jalan, menghitung berat netto, memvalidasi selisih berat terhadap toleransi komoditas, serta menyimpan riwayat dan rekap transaksi.

Dibuat menggunakan **C# Windows Forms**, **.NET 10** dan **PostgreSQL**.

## Fitur Utama

- Login dengan role **Pekerja** dan **Mandor**.
- Pencatatan penerimaan berdasarkan nomor Surat Jalan.
- Pencatatan driver, asal lahan, komoditas, tanggal, dan berat Surat Jalan.
- Perhitungan otomatis berat netto dari berat kotor dan tara.
- Validasi deviasi berat berdasarkan toleransi setiap komoditas.
- Riwayat log dengan status `AMAN`, `ANOMALI`, `APPROVED`, atau `REJECTED`.
- Approval transaksi anomali oleh Mandor.
- Master komoditas dan toleransi persentase.
- Rekap laporan berdasarkan periode dan komoditas.

## Teknologi

| Komponen | Teknologi |
| --- | --- |
| Bahasa | C# |
| Framework | .NET 10 (`net10.0-windows`) |
| Antarmuka | Windows Forms |
| Database | PostgreSQL |
| Database driver | Npgsql 10.0.3 |
| Arsitektur | MVC sederhana dengan DAO |

## Prasyarat

1. Windows.
2. Visual Studio 2026 atau IDE yang mendukung .NET 10 dan Windows Forms.
3. .NET 10 SDK/Targeting Pack.
4. PostgreSQL Server yang sedang berjalan.
5. Git, jika ingin melakukan clone melalui terminal.

## Cara Clone

```powershell
git clone https://github.com/RobbyIbrahimovic/TimbangCrop.git
cd TimbangCrop
```

Buka solution `TImbangCrop.slnx` menggunakan Visual Studio.

## Konfigurasi Database

Connection string saat ini berada di `TImbangCrop/Data/DatabaseHelper.cs` dengan konfigurasi default:

| Pengaturan | Nilai |
| --- | --- |
| Host | `localhost` |
| Port | `5432` |
| Database | `timbangcrop_db` |
| Username | `postgres` |
| Password | `Tecno12345` |

Buat database terlebih dahulu:

```sql
CREATE DATABASE timbangcrop_db;
```

> **Penting:** password tersebut adalah konfigurasi bawaan kode. Untuk penggunaan nyata, ubah connection string dan jangan menyimpan password database produksi langsung di source code atau repository publik.

### Schema PostgreSQL

Jalankan script berikut pada database `timbangcrop_db`:

```sql
CREATE TABLE users (
    id_user VARCHAR(50) PRIMARY KEY,
    nama VARCHAR(150) NOT NULL,
    username VARCHAR(100) UNIQUE NOT NULL,
    password_hash VARCHAR(255) NOT NULL,
    role VARCHAR(30) NOT NULL CHECK (role IN ('Pekerja', 'Mandor'))
);

CREATE TABLE komoditas (
    id_komoditas VARCHAR(50) PRIMARY KEY,
    nama_komoditas VARCHAR(150) NOT NULL,
    toleransi_persen DOUBLE PRECISION NOT NULL CHECK (toleransi_persen >= 0)
);

CREATE TABLE penerimaan_barang (
    id_penerimaan VARCHAR(50) PRIMARY KEY,
    no_surat_jalan VARCHAR(100) NOT NULL,
    nama_driver VARCHAR(150) NOT NULL,
    asal_lahan VARCHAR(150),
    id_komoditas VARCHAR(50) NOT NULL REFERENCES komoditas(id_komoditas),
    berat_surat_jalan DOUBLE PRECISION NOT NULL CHECK (berat_surat_jalan > 0),
    tanggal TIMESTAMP NOT NULL
);

CREATE TABLE penimbangan (
    id_timbangan VARCHAR(50) PRIMARY KEY,
    id_penerimaan VARCHAR(50) NOT NULL REFERENCES penerimaan_barang(id_penerimaan),
    berat_kotor DOUBLE PRECISION NOT NULL CHECK (berat_kotor >= 0),
    berat_tara DOUBLE PRECISION NOT NULL CHECK (berat_tara >= 0),
    berat_netto DOUBLE PRECISION NOT NULL CHECK (berat_netto >= 0)
);

CREATE TABLE log_penimbangan (
    id_log VARCHAR(50) PRIMARY KEY,
    id_timbangan VARCHAR(50) NOT NULL REFERENCES penimbangan(id_timbangan),
    timestamp TIMESTAMP NOT NULL,
    status VARCHAR(30) NOT NULL,
    pesan_detail TEXT
);
```

Tambahkan data awal agar dapat login dan memilih komoditas:

```sql
INSERT INTO users (id_user, nama, username, password_hash, role)
VALUES
    ('USR-001', 'Pekerja Demo', 'pekerja', 'pekerja123', 'Pekerja'),
    ('USR-002', 'Mandor Demo', 'mandor', 'mandor123', 'Mandor');

INSERT INTO komoditas (id_komoditas, nama_komoditas, toleransi_persen)
VALUES
    ('KMD-001', 'Jagung', 5),
    ('KMD-002', 'Padi', 3);
```

> Implementasi login saat ini membandingkan input dengan kolom `password_hash` secara langsung. Untuk aplikasi produksi, gunakan PBKDF2, bcrypt, atau Argon2 dan simpan secret di konfigurasi yang aman.

Jika konfigurasi PostgreSQL berbeda, ubah `connString` pada `TImbangCrop/Data/DatabaseHelper.cs`:

```text
Host=localhost;Port=5432;Database=timbangcrop_db;Username=postgres;Password=PASSWORD_ANDA
```

## Cara Menjalankan Program

### Visual Studio

1. Pastikan PostgreSQL aktif dan schema sudah dibuat.
2. Pastikan connection string sudah benar.
3. Buka `TImbangCrop.slnx`.
4. Jadikan project `TimbangCrop` sebagai startup project.
5. Jalankan dengan **Start** atau tekan `F5`.
6. Login menggunakan akun pada tabel `users`.

### .NET CLI

```powershell
dotnet restore .\TImbangCrop\TimbangCrop.csproj
dotnet build .\TImbangCrop\TimbangCrop.csproj
dotnet run --project .\TImbangCrop\TimbangCrop.csproj
```

Karena targetnya `net10.0-windows`, aplikasi hanya dapat dijalankan pada Windows.

## Alur Penggunaan

1. Login sebagai Pekerja atau Mandor.
2. Isi **Input Penerimaan SJ** dengan data Surat Jalan, driver, komoditas, dan berat.
3. Pada **Penimbangan / Validasi**, isi berat kotor dan berat tara.
4. Sistem menghitung `Berat Netto = max(0, Berat Kotor - Berat Tara)`.
5. Sistem menghitung `Deviasi (%) = |Netto - Berat Surat Jalan| / Berat Surat Jalan × 100`.
6. Jika deviasi berada dalam toleransi, status menjadi `AMAN`; jika tidak, status menjadi `ANOMALI`.
7. Mandor meninjau anomali melalui **Approval Mandor**, lalu memilih `APPROVED` atau `REJECTED`.
8. **Riwayat Log** menampilkan seluruh validasi dan keputusan.
9. **Rekap Laporan** menampilkan jumlah trip, total berat Surat Jalan, total netto, anomali, dan transaksi tertahan.

## Struktur Folder dan MVC

```text
TImbangCrop/
├── Controllers/       Validasi bisnis dan pencatatan transaksi
├── Data/              DAO serta helper koneksi PostgreSQL
├── Models/            Objek data dan aturan domain
├── Views/             Form Windows Forms dan interaksi pengguna
├── AppCore.cs         State pengguna yang sedang login
├── Program.cs         Entry point aplikasi
└── TimbangCrop.csproj Konfigurasi project dan dependency
```

### Model

Folder `Models` berisi objek domain seperti `User`, `Pekerja`, `Mandor`, `PenerimaanBarang`, `Penimbangan`, `Komoditas`, `VerificationResult`, dan `RekapLaporan`. Model `Penimbangan` menghitung netto serta menolak berat negatif. Model `User` menentukan hak akses modul berdasarkan role.

### View

Folder `Views` berisi form antarmuka: `FormLogin`, `FormMainShell`, `FormInputPenerimaan`, `FormPenimbangan`, `FormMasterKomoditas`, `FormApprovalMandor`, `FormRiwayatLog`, dan `FormRekapLaporan`. View menerima input, memanggil proses yang diperlukan, lalu menampilkan hasilnya.

### Controller

Folder `Controllers` menangani proses bisnis. `PercentageToleranceValidator` menghitung deviasi dan menentukan `AMAN` atau `ANOMALI`, sedangkan `TransactionLogger` menyimpan hasil proses ke log. Interface `IVerificationValidator` dan `ILogAuditor` memisahkan kontrak dari implementasinya.

### Data Access Object (DAO)

Folder `Data` memisahkan akses database dari tampilan:

- `DatabaseHelper`: membuat koneksi PostgreSQL menggunakan Npgsql.
- `UserDAO`: autentikasi pengguna.
- `PenimbanganDAO`: penerimaan, penimbangan, log, dan komoditas.
- `LogPenimbanganDAO`: riwayat log.
- `LaporanDAO`: anomali dan rekap laporan.

Alur sederhananya:

```text
View menerima input
    ↓
Model menyimpan data dan aturan domain
    ↓
Controller menjalankan validasi bisnis
    ↓
DAO membaca/menulis PostgreSQL
    ↓
View menampilkan hasil
```

## Status Transaksi

| Status | Keterangan |
| --- | --- |
| `AMAN` | Deviasi berada dalam batas toleransi komoditas. |
| `ANOMALI` | Deviasi melebihi batas toleransi dan perlu ditinjau. |
| `APPROVED` | Transaksi anomali disetujui Mandor. |
| `REJECTED` | Transaksi anomali ditolak Mandor. |

## Pengembangan

Saat menambah fitur, letakkan aturan domain di `Models`, validasi di `Controllers`, query di DAO pada `Data`, dan interaksi pengguna di `Views`. Sebelum commit, jalankan:

```powershell
dotnet build .\TImbangCrop\TimbangCrop.csproj
```

## Lisensi

Lisensi proyek belum ditentukan. Tambahkan file dan informasi lisensi sebelum distribusi publik.
