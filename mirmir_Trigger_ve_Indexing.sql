USE mırmır;
GO

CREATE TRIGGER trg_HayvanGuncellemeKaydet
ON Hayvanlar
AFTER UPDATE
AS
BEGIN
    SET NOCOUNT ON;

    INSERT INTO HayvanGuncellemeleri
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
        d.DegisiklikAlani,
        d.EskiDeger,
        d.YeniDeger,
        N'Hayvan bilgisi güncellendi.',
        SYSDATETIME()
    FROM inserted i
    INNER JOIN deleted eski
        ON i.HayvanID = eski.HayvanID
    CROSS APPLY
    (
        VALUES
        (N'HayvanAdi', CONVERT(NVARCHAR(500), eski.HayvanAdi), CONVERT(NVARCHAR(500), i.HayvanAdi)),
        (N'Tur', CONVERT(NVARCHAR(500), eski.Tur), CONVERT(NVARCHAR(500), i.Tur)),
        (N'Irk', CONVERT(NVARCHAR(500), eski.Irk), CONVERT(NVARCHAR(500), i.Irk)),
        (N'Yas', CONVERT(NVARCHAR(500), eski.Yas), CONVERT(NVARCHAR(500), i.Yas)),
        (N'Cinsiyet', CONVERT(NVARCHAR(500), eski.Cinsiyet), CONVERT(NVARCHAR(500), i.Cinsiyet)),
        (N'AsiDurumu', CONVERT(NVARCHAR(500), eski.AsiDurumu), CONVERT(NVARCHAR(500), i.AsiDurumu)),
        (N'Karakter', CONVERT(NVARCHAR(500), eski.Karakter), CONVERT(NVARCHAR(500), i.Karakter)),
        (N'Aciklama', CONVERT(NVARCHAR(500), eski.Aciklama), CONVERT(NVARCHAR(500), i.Aciklama)),
        (N'Sehir', CONVERT(NVARCHAR(500), eski.Sehir), CONVERT(NVARCHAR(500), i.Sehir)),
        (N'SahiplendirmeDurumu', CONVERT(NVARCHAR(500), eski.SahiplendirmeDurumu), CONVERT(NVARCHAR(500), i.SahiplendirmeDurumu)),
        (N'HastalikDurumu', CONVERT(NVARCHAR(500), eski.HastalikDurumu), CONVERT(NVARCHAR(500), i.HastalikDurumu)),
        (N'HastalikAciklamasi', CONVERT(NVARCHAR(500), eski.HastalikAciklamasi), CONVERT(NVARCHAR(500), i.HastalikAciklamasi))
    ) d(DegisiklikAlani, EskiDeger, YeniDeger)
    WHERE EXISTS
    (
        SELECT d.EskiDeger
        EXCEPT
        SELECT d.YeniDeger
    );
END;
GO

USE mırmır;
GO

SELECT
    OBJECT_NAME(object_id) AS TabloAdi,
    name AS IndeksAdi,
    type_desc AS IndeksTuru
FROM sys.indexes
WHERE object_id IN
(
    OBJECT_ID('Hayvanlar'),
    OBJECT_ID('HayvanGuncellemeleri')
)
AND name IS NOT NULL
ORDER BY TabloAdi;

USE mırmır;
GO

CREATE NONCLUSTERED INDEX IX_Hayvanlar_Tur
ON Hayvanlar (Tur);
GO

Sonuçlar bSELECT
    name AS IndeksAdi,
    type_desc AS IndeksTuru
FROM sys.indexes
WHERE object_id = OBJECT_ID('Hayvanlar')
AND name = 'IX_Hayvanlar_Tur';

USE mırmır;
GO

SELECT *
FROM sys.indexes;
GO

USE mırmır;
GO

SELECT *
FROM sys.indexes
WHERE object_id = OBJECT_ID('dbo.Hayvanlar')
AND name = 'IX_Hayvanlar_Tur';

USE mırmır;
GO

CREATE NONCLUSTERED INDEX IX_HayvanGuncellemeleri_HayvanID
ON HayvanGuncellemeleri (HayvanID);
GO

USE mırmır;
GO

SELECT *
FROM sys.indexes
WHERE object_id = OBJECT_ID('dbo.HayvanGuncellemeleri')
AND name = 'IX_HayvanGuncellemeleri_HayvanID';

USE mırmır;
GO

CREATE NONCLUSTERED INDEX IX_Hayvanlar_Sehir
ON Hayvanlar (Sehir);
GO

SELECT *
FROM sys.indexes
WHERE object_id = OBJECT_ID('dbo.Hayvanlar')
AND name = 'IX_Hayvanlar_Sehir';


