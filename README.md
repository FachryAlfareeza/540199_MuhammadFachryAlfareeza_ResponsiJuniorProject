# Latihan Responsi 2 Junior Project

Proyek latihan: **Developer Team Performance Tracker**, tema responsi 12 Desember 2025 yang direkonstruksi dari repo kakak tingkat.
C# Windows Forms (.NET 8) + PostgreSQL + Npgsql.

> **Ini bahan belajar, dibuat dengan bantuan AI.** Responsi melarang AI untuk kode dan UI, jadi jangan dikumpulkan atau disalin saat ujian. Pakai sebagai pembanding setelah membuatnya sendiri.

![Tampilan aplikasi](docs/tampilan.png)

## Menjalankan

1. Di pgAdmin, buat database `responsi`.
2. Klik database itu, buka Query Tool, lalu jalankan [`database/schema.sql`](database/schema.sql).
3. Samakan port dan password di [`Responsi/Db.cs`](Responsi/Db.cs) dengan pgAdmin. Bawaannya port `5432`, password `informatika`.
4. Buka `Responsi.sln` di Visual Studio, tekan F5.

[`database/test.sql`](database/test.sql) mengecek fungsi satu per satu. Jalankan di database yang masih baru.

## Bagian worksheet dan kodenya

| Worksheet | Lihat |
|---|---|
| **Wajib:** Tampilan | gambar di atas |
| **Wajib:** Enkapsulasi dan inheritance | [`Developer.cs`](Responsi/Developer.cs): field private + property, `FullTime : Developer` |
| **Wajib:** ERD | pgAdmin → klik kanan database → ERD For Database |
| **Wajib:** Kode CRUD | [`Form1.cs`](Responsi/Form1.cs): `btnInsert_Click`, `btnUpdate_Click`, `btnDelete_Click`, `LoadData` |
| **Opsional:** Polimorfisme dan abstraksi | [`Developer.cs`](Responsi/Developer.cs): `abstract class`, `override HitungSkor` / `HitungGaji` |
| **Opsional:** Fungsi Postgres | [`schema.sql`](database/schema.sql): `dev_insert`, `dev_update`, `dev_delete`, `dev_select` |

## ERD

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

## Rumus

| Status | Skor | Gaji |
|---|---|---|
| Full Time | 10 × fitur − 5 × bug, minimum 0 | 5.000.000 + skor × 20.000 |
| Freelance | 100 × (1 − 2 × bug / (3 × fitur)), minimum 0 | per fitur: skor ≥ 80 → 500.000; 50–79 → 400.000; < 50 → 250.000 |

Insert dan update ditolak kalau total gaji satu proyek melebihi budget.

| Uji | Skor | Gaji |
|---|---|---|
| Full Time, 9 fitur, 1 bug | 85 | 6.700.000 |
| Freelance, 8 fitur, 2 bug | 83,33 | 4.000.000 |
| Freelance, 3 fitur, 0 bug | 100 | 1.500.000 |
| Freelance, 0 fitur, 4 bug | 0 | 0 |
