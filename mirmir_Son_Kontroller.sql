USE mırmır;
GO

SELECT 
    TABLE_NAME
FROM INFORMATION_SCHEMA.TABLES
WHERE TABLE_TYPE = 'BASE TABLE'
ORDER BY TABLE_NAME;

SELECT
    OBJECT_NAME(parent_object_id) AS BagliTablo,
    name AS IliskiAdi,
    OBJECT_NAME(referenced_object_id) AS ReferansTablo
FROM sys.foreign_keys
ORDER BY BagliTablo;

SELECT
    fk.name AS IliskiAdi,
    tp.name AS BagliTablo,
    cp.name AS BagliSutun,
    tr.name AS ReferansTablo,
    cr.name AS ReferansSutun
FROM sys.foreign_keys fk
INNER JOIN sys.foreign_key_columns fkc
    ON fk.object_id = fkc.constraint_object_id
INNER JOIN sys.tables tp
    ON fkc.parent_object_id = tp.object_id
INNER JOIN sys.columns cp
    ON fkc.parent_object_id = cp.object_id
    AND fkc.parent_column_id = cp.column_id
INNER JOIN sys.tables tr
    ON fkc.referenced_object_id = tr.object_id
INNER JOIN sys.columns cr
    ON fkc.referenced_object_id = cr.object_id
    AND fkc.referenced_column_id = cr.column_id
ORDER BY tp.name;

SELECT
    name AS ProcedureAdi
FROM sys.procedures
ORDER BY name;

USE mırmır;
GO

SELECT 'Hayvanlar' AS Tablo, COUNT(*) AS Kayit FROM Hayvanlar
UNION ALL
SELECT 'Kullanicilar', COUNT(*) FROM Kullanicilar
UNION ALL
SELECT 'HayvanFotograflari', COUNT(*) FROM HayvanFotograflari
UNION ALL
SELECT 'HayvanGuncellemeleri', COUNT(*) FROM HayvanGuncellemeleri
UNION ALL
SELECT 'Mesajlar', COUNT(*) FROM Mesajlar
UNION ALL
SELECT 'KullaniciAdresleri', COUNT(*) FROM KullaniciAdresleri
UNION ALL
SELECT 'PetTaksi', COUNT(*) FROM PetTaksi
UNION ALL
SELECT 'SaglikDurumu', COUNT(*) FROM SaglikDurumu
UNION ALL
SELECT 'SahiplenmeTalepleri', COUNT(*) FROM SahiplenmeTalepleri
UNION ALL
SELECT 'Bagislar', COUNT(*) FROM Bagislar
UNION ALL
SELECT 'YardimKampanyalari', COUNT(*) FROM YardimKampanyalari
UNION ALL
SELECT 'VeterinerKayitlari', COUNT(*) FROM VeterinerKayitlari;

SELECT 'Kullanicilar' AS Tablo, COUNT(*) AS Kayit FROM Kullanicilar
UNION ALL
SELECT 'HayvanFotograflari', COUNT(*) FROM HayvanFotograflari
UNION ALL
SELECT 'HayvanGuncellemeleri', COUNT(*) FROM HayvanGuncellemeleri
UNION ALL
SELECT 'Mesajlar', COUNT(*) FROM Mesajlar
UNION ALL
SELECT 'KullaniciAdresleri', COUNT(*) FROM KullaniciAdresleri
UNION ALL
SELECT 'PetTaksi', COUNT(*) FROM PetTaksi
UNION ALL
SELECT 'SaglikDurumu', COUNT(*) FROM SaglikDurumu
UNION ALL
SELECT 'YardimKampanyalari', COUNT(*) FROM YardimKampanyalari
UNION ALL
SELECT 'VeterinerKayitlari', COUNT(*) FROM VeterinerKayitlari;



DBCC CHECKCONSTRAINTS WITH ALL_CONSTRAINTS;

USE mırmır;
GO

SELECT COUNT(*) AS ViewSayisi
FROM sys.views;

SELECT name AS ViewAdi
FROM sys.views
ORDER BY name;

SELECT TOP 5 * FROM vw_BagislariListele;