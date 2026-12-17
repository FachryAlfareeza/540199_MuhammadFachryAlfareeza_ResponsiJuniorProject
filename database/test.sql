-- Cek fungsi satu per satu setelah schema.sql. Hasil yang benar ada di komentar.
select dev_insert('Budi',1,'Full Time',9,1);      -- 1
select * from dev_select();                       -- 1 baris
select dev_update(1,'Budi',2,'Freelance',8,2);    -- 1
select dev_delete(1);                             -- 1
select dev_delete(1);                             -- 0, karena sudah terhapus
