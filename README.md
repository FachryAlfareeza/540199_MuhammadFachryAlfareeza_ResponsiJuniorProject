# Responsi 2 Junior Project

**Developer Team Performance Tracker**: aplikasi desktop untuk mencatat developer di setiap proyek, lalu menghitung skor kinerja dan gajinya.

Dibuat dengan C# Windows Forms (.NET 8), PostgreSQL, dan Npgsql. Kode dibuat dengan bantuan AI (Claude).

![Tampilan aplikasi](docs/tampilan.png)

## Fitur

- Tambah, ubah, hapus, dan lihat data developer.
- Skor dan gaji dihitung otomatis sesuai status kontrak, lalu ditampilkan di tabel.
- Input kosong, bukan angka, atau negatif ditolak dengan pesan kesalahan.
- Insert dan update ditolak jika total gaji satu proyek melebihi budget.

## Cara menjalankan

1. Buat database `responsi` di pgAdmin.
2. Buka Query Tool pada database itu, lalu jalankan [`database/schema.sql`](database/schema.sql).
3. Sesuaikan port dan password di [`Responsi/Db.cs`](Responsi/Db.cs) dengan PostgreSQL di komputer Anda.
4. Buka `Responsi.sln` di Visual Studio, lalu tekan F5.

## Struktur kode

| File | Isi |
|---|---|
| [`Developer.cs`](Responsi/Developer.cs) | Kelas `Developer`, `FullTime`, dan `Freelance` |
| [`Form1.cs`](Responsi/Form1.cs) | Logika form dan CRUD |
| [`Db.cs`](Responsi/Db.cs) | Koneksi dan query ke PostgreSQL |
| [`schema.sql`](database/schema.sql) | Tabel, data awal, dan fungsi PostgreSQL |
| [`test.sql`](database/test.sql) | Uji fungsi, untuk database yang masih baru |

## Konsep OOP

| Konsep | Penerapan |
|---|---|
| Enkapsulasi | Field `_nama`, `_fitur`, `_bug` bersifat private dan diakses lewat property yang memvalidasi nilainya |
| Inheritance | `FullTime` dan `Freelance` mewarisi `Developer` |
| Abstraksi | `Developer` adalah abstract class dengan method `HitungSkor()` dan `HitungGaji()` |
| Polimorfisme | Setiap turunan meng-override kedua method itu dengan rumusnya sendiri |

## Rumus

| Status | Skor (minimum 0) | Gaji (Rp) |
|---|---|---|
| Full Time | 10 × fitur − 5 × bug | 5.000.000 + skor × 20.000 |
| Freelance | 100 × (1 − 2 × bug / (3 × fitur)) | fitur × tarif |

Tarif Freelance per fitur: 500.000 untuk skor ≥ 80, 400.000 untuk skor ≥ 50, dan 250.000 untuk skor di bawah 50. Jika fitur 0, skor dan gajinya 0.

## ERD

Satu proyek memiliki banyak developer.

```mermaid
erDiagram
    proyek ||--o{ developer : memiliki
    proyek {
        int id_proyek PK
        varchar nama_proyek
        varchar client
        numeric budget
    }
    developer {
        int id_dev PK
        int id_proyek FK
        varchar nama_dev
        varchar status_kontrak
        int fitur_selesai
        int jumlah_bug
    }
```

Fungsi PostgreSQL: `dev_insert`, `dev_update`, `dev_delete`, `dev_select`, dan `proyek_select`.
