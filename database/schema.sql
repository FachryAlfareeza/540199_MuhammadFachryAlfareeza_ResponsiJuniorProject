-- Jalankan di Query Tool pada database "responsi" (bukan "postgres").
-- Urutan: tabel induk -> tabel anak -> data awal -> fungsi.

create table proyek (
  id_proyek serial primary key,
  nama_proyek varchar(100) not null,
  client varchar(100),
  budget numeric(15,2));

create table developer (
  id_dev serial primary key,
  id_proyek int not null references proyek(id_proyek),
  nama_dev varchar(100) not null,
  status_kontrak varchar(20) not null,
  fitur_selesai int not null,
  jumlah_bug int not null);

insert into proyek(nama_proyek,client,budget) values
  ('Web Company Profile','CV Sejahtera',8000000),
  ('Sistem Parkir QR','Dinas Perhubungan',15000000),
  ('IoT Agriculture App','Tani Maju Indonesia',25000000),
  ('E-Commerce Startup','PT Maju Mundur',100000000),
  ('Ai Fraud Detection','Unicorn Fintech',1500000000);

create or replace function dev_insert
(_nama varchar,_idp int,_status varchar,_fitur int,_bug int)
returns int language plpgsql as $$
begin
  insert into developer(nama_dev,id_proyek,status_kontrak,fitur_selesai,jumlah_bug)
  values(_nama,_idp,_status,_fitur,_bug);
  if found then return 1; else return 0; end if;
end $$;

create or replace function dev_update
(_id int,_nama varchar,_idp int,_status varchar,_fitur int,_bug int)
returns int language plpgsql as $$
begin
  update developer set nama_dev=_nama, id_proyek=_idp, status_kontrak=_status,
         fitur_selesai=_fitur, jumlah_bug=_bug
  where id_dev=_id;
  if found then return 1; else return 0; end if;
end $$;

create or replace function dev_delete(_id int)
returns int language plpgsql as $$
begin
  delete from developer where id_dev=_id;
  if found then return 1; else return 0; end if;
end $$;

create or replace function dev_select()
returns table(_id int,_nama varchar,_idp int,_proyek varchar,
              _status varchar,_fitur int,_bug int)
language plpgsql as $$
begin
  return query
  select d.id_dev,d.nama_dev,d.id_proyek,p.nama_proyek,
         d.status_kontrak,d.fitur_selesai,d.jumlah_bug
  from developer d
  join proyek p on p.id_proyek=d.id_proyek
  order by d.id_dev;
end $$;

create or replace function proyek_select()
returns table(_id int,_nama varchar,_budget numeric)
language plpgsql as $$
begin
  return query select id_proyek,nama_proyek,budget from proyek order by id_proyek;
end $$;
