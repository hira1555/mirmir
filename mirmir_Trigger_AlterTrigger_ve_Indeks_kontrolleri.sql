USE mırmır;
GO

SELECT
    name AS TriggerAdi,
    OBJECT_NAME(parent_id) AS TabloAdi,
    is_disabled AS DevreDisiMi
FROM sys.triggers
WHERE parent_class = 1;

USE mırmır;
GO

EXEC sp_helptext 'trg_HayvanGuncellemeleri';

USE mırmır;
GO

SELECT
    name AS TriggerAdi,
    OBJECT_NAME(parent_id) AS TabloAdi
FROM sys.triggers;

USE mırmır;
GO

SELECT OBJECT_DEFINITION(OBJECT_ID('dbo.trg_Hayvanguncellemeleri')) AS TriggerKodu;

USE mırmır;
GO

SELECT
    s.name AS SemaAdi,
    t.name AS TriggerAdi,
    OBJECT_NAME(t.parent_id) AS TabloAdi,
    t.type_desc AS Tur
FROM sys.triggers t
JOIN sys.schemas s
    ON s.schema_id = OBJECT_SCHEMA_ID(t.parent_id)
WHERE t.name = 'trg_Hayvanguncellemleri';

USE mırmır;
GO

SELECT
    name AS TriggerAdi,
    OBJECT_SCHEMA_NAME(object_id) AS SemaAdi,
    OBJECT_NAME(parent_id) AS TabloAdi,
    is_disabled AS DevreDisiMi
FROM sys.triggers
WHERE name = 'trg_Hayvanguncellemeleri';

USE mırmır;
GO

SELECT name
FROM sys.triggers
WHERE name = 'trg_Hayvanguncellemeleri';

SELECT DB_NAME() AS SuankiVeritabani;

SELECT
    name,
    OBJECT_NAME(parent_id) AS TabloAdi,
    is_disabled
FROM mırmır.sys.triggers;

SELECT
    name AS TriggerAdi,
    OBJECT_NAME(parent_id) AS TabloAdi,
    is_disabled AS DevreDisiMi
FROM sys.triggers;






ALTER TRIGGER [dbo].[trg_Hayvanguncellemekaydet]
ON [dbo].[Hayvanlar]
AFTER UPDATE
AS
BEGIN
    SET NOCOUNT ON;

    INSERT INTO [dbo].[HayvanGuncellemeleri]
    (
        HayvanID,
        DegisiklikTuru,
        DegisiklikAlani,
        EskiDeger,
        YeniDeger,
        GuncellemeAciklamasi,
        GuncellemeTarihi
    )
    SELECT
        i.HayvanID,
        N'Güncelleme',
        v.DegisiklikAlani,
        v.EskiDeger,
        v.YeniDeger,
        N'Hayvan bilgisi güncellendi',
        SYSDATETIME()
    FROM inserted i
    INNER JOIN deleted d
        ON i.HayvanID = d.HayvanID
    CROSS APPLY
    (
        VALUES
        (N'HayvanAdi', CONVERT(NVARCHAR(500), d.HayvanAdi), CONVERT(NVARCHAR(500), i.HayvanAdi)),
        (N'Tur', CONVERT(NVARCHAR(500), d.Tur), CONVERT(NVARCHAR(500), i.Tur)),
        (N'Irk', CONVERT(NVARCHAR(500), d.Irk), CONVERT(NVARCHAR(500), i.Irk)),
        (N'Yas', CONVERT(NVARCHAR(500), d.Yas), CONVERT(NVARCHAR(500), i.Yas)),
        (N'Cinsiyet', CONVERT(NVARCHAR(500), d.Cinsiyet), CONVERT(NVARCHAR(500), i.Cinsiyet)),
        (N'AsiDurumu', CONVERT(NVARCHAR(500), d.AsiDurumu), CONVERT(NVARCHAR(500), i.AsiDurumu)),
        (N'Karakter', CONVERT(NVARCHAR(500), d.Karakter), CONVERT(NVARCHAR(500), i.Karakter)),
        (N'Aciklama', CONVERT(NVARCHAR(500), d.Aciklama), CONVERT(NVARCHAR(500), i.Aciklama)),
        (N'Sehir', CONVERT(NVARCHAR(500), d.Sehir), CONVERT(NVARCHAR(500), i.Sehir)),
        (N'SahiplendirmeDurumu', CONVERT(NVARCHAR(500), d.SahiplendirmeDurumu), CONVERT(NVARCHAR(500), i.SahiplendirmeDurumu)),
        (N'HastalikDurumu', CONVERT(NVARCHAR(500), d.HastalikDurumu), CONVERT(NVARCHAR(500), i.HastalikDurumu)),
        (N'HastalikAciklamasi', CONVERT(NVARCHAR(500), d.HastalikAciklamasi), CONVERT(NVARCHAR(500), i.HastalikAciklamasi))
    ) v (DegisiklikAlani, EskiDeger, YeniDeger)
    WHERE EXISTS
    (
        SELECT v.EskiDeger
        EXCEPT
        SELECT v.YeniDeger
    );
END;
GO

SELECT
    name AS TriggerAdi,
    is_disabled AS DevreDisiMi
FROM sys.triggers
WHERE name = 'trg_Hayvanguncellemekaydet';

SELECT COUNT(*) AS MevcutKayitSayisi
FROM HayvanGuncellemeleri;

SELECT
    OBJECT_NAME(object_id) AS TabloAdi,
    name AS IndeksAdi
FROM sys.indexes
WHERE name IN (
    'IX_Hayvanlar_Tur',
    'IX_HayvanGuncellemeleri_HayvanID',
    'IX_Hayvanlar_Sehir'
);

SELECT
    t.name AS TabloAdi,
    i.name AS IndeksAdi,
    c.name AS SutunAdi
FROM sys.indexes i
INNER JOIN sys.index_columns ic
    ON i.object_id = ic.object_id
    AND i.index_id = ic.index_id
INNER JOIN sys.columns c
    ON ic.object_id = c.object_id
    AND ic.column_id = c.column_id
INNER JOIN sys.tables t
    ON i.object_id = t.object_id
WHERE i.name IS NOT NULL
AND i.name IN (
    'IX_Hayvanlar_Tur',
    'IX_Hayvanlar_Sehir',
    'IX_HayvanGuncellemeleri_HayvanID'
);

SELECT
    name AS TriggerAdi,
    OBJECT_NAME(parent_id) AS TabloAdi,
    is_disabled AS DevreDisi
FROM sys.triggers
WHERE parent_class = 1;