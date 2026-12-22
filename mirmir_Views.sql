USE mırmır;
GO

SELECT name
FROM sys.views;

USE mırmır;
GO

CREATE VIEW vw_HayvanVeterinerKayitSayisi
AS
SELECT
    H.HayvanID,
    H.HayvanAdi,
    COUNT(V.HayvanID) AS VeterinerKayitSayisi
FROM Hayvanlar H
LEFT JOIN VeterinerKayitlari V
    ON H.HayvanID = V.HayvanID
GROUP BY
    H.HayvanID,
    H.HayvanAdi;
GO

SELECT *
FROM vw_HayvanVeterinerKayitSayisi;

USE mırmır;
GO

CREATE VIEW vw_OkunmamisMesajlar
AS
SELECT
    MesajID,
    GonderenID,
    AliciID,
    MesajIcerigi,
    GonderimTarihi
FROM Mesajlar
WHERE Okundu = 0;
GO
SELECT *
FROM vw_OkunmamisMesajlar;

USE mırmır;
GO

CREATE VIEW vw_SahiplendirmeDurumSayilari
AS
SELECT
    SahiplendirmeDurumu,
    COUNT(*) AS HayvanSayisi
FROM Hayvanlar
GROUP BY SahiplendirmeDurumu;
GO

SELECT *
FROM vw_SahiplendirmeDurumSayilari;

USE mırmır;
GO

CREATE VIEW vw_EnCokBagisAlanKampanya
AS
SELECT TOP 1
    Y.KampanyaID,
    Y.KampanyaAdi,
    SUM(B.BagisMiktari) AS ToplamBagis
FROM YardimKampanyalari Y
INNER JOIN Bagislar B
    ON Y.KampanyaID = B.KampanyaID
WHERE B.Birim = N'TL'
GROUP BY Y.KampanyaID, Y.KampanyaAdi
ORDER BY SUM(B.BagisMiktari) DESC;
GO

SELECT *
FROM vw_EnCokBagisAlanKampanya;

USE mırmır;
GO

CREATE VIEW vw_KullaniciToplamTLBagislari
AS
SELECT
    KullaniciID,
    SUM(BagisMiktari) AS ToplamBagis
FROM Bagislar
WHERE Birim = N'TL'
GROUP BY KullaniciID;
GO

SELECT *
FROM vw_KullaniciToplamTLBagislari;

USE mırmır;
GO

CREATE VIEW vw_HayvanVeterinerDetaylari
AS
SELECT
    H.HayvanAdi,
    V.*
FROM Hayvanlar H
INNER JOIN VeterinerKayitlari V
    ON H.HayvanID = V.HayvanID;
GO

SELECT *
FROM vw_HayvanVeterinerDetaylari;

USE mırmır;
GO

CREATE VIEW vw_ToplamTLBagis
AS
SELECT
    SUM(BagisMiktari) AS ToplamBagis
FROM Bagislar
WHERE Birim = N'TL';
GO

SELECT *
FROM vw_ToplamTLBagis;

USE mırmır;
GO

CREATE VIEW vw_HayvanSahiplenmeTalepSayisi
AS
SELECT
    H.HayvanID,
    H.HayvanAdi,
    COUNT(S.TalepID) AS TalepSayisi
FROM Hayvanlar H
LEFT JOIN SahiplenmeTalepleri S
    ON H.HayvanID = S.HayvanID
GROUP BY H.HayvanID, H.HayvanAdi;
GO
SELECT *
FROM vw_HayvanSahiplenmeTalepSayisi;

USE mırmır;
GO

CREATE VIEW vw_SehreGoreHayvanSayisi
AS
SELECT
    Sehir,
    COUNT(*) AS HayvanSayisi
FROM Hayvanlar
GROUP BY Sehir;
GO

SELECT *
FROM vw_SehreGoreHayvanSayisi;

USE mırmır;
GO

CREATE VIEW vw_EnCokTalepAlanHayvan
AS
SELECT TOP 1
    HayvanID,
    COUNT(*) AS TalepSayisi
FROM SahiplenmeTalepleri
GROUP BY HayvanID
ORDER BY COUNT(*) DESC;
GO

SELECT *
FROM vw_EnCokTalepAlanHayvan;

USE mırmır;
GO

CREATE VIEW vw_EnCokTLBagisYapanKullanici
AS
SELECT TOP 1
    KullaniciID,
    SUM(BagisMiktari) AS ToplamBagis
FROM Bagislar
WHERE Birim = N'TL'
GROUP BY KullaniciID
ORDER BY SUM(BagisMiktari) DESC;
GO

SELECT *
FROM vw_EnCokTLBagisYapanKullanici;

USE mırmır;
GO

SELECT name
FROM sys.views
ORDER BY name;

CREATE OR ALTER VIEW vw_SahiplendirilebilirHayvanlar
AS
SELECT
    HayvanID,
    HayvanAdi,
    Tur,
    Irk,
    Sehir,
    SahiplendirmeDurumu
FROM Hayvanlar
WHERE ISNULL(SahiplendirmeDurumu, '') <> N'Sahiplendirildi';
GO

CREATE OR ALTER VIEW vw_HayvanlarSehreGore
AS
SELECT
    HayvanID,
    HayvanAdi,
    Tur,
    Irk,
    Sehir
FROM Hayvanlar
WHERE Sehir = N'Burdur';
GO

CREATE OR ALTER VIEW vw_KedileriListele
AS
SELECT
    HayvanID,
    HayvanAdi,
    Tur,
    Irk,
    Sehir
FROM Hayvanlar
WHERE Tur = N'kedi';
GO

CREATE OR ALTER VIEW vw_SahiplenmeTalepleri
AS
SELECT
    TalepID,
    KullaniciID,
    HayvanID,
    TalepTarihi,
    TalepDurumu
FROM SahiplenmeTalepleri;
GO

CREATE OR ALTER VIEW vw_BeklemedeSahiplenmeTalepleri
AS
SELECT *
FROM SahiplenmeTalepleri
WHERE TalepDurumu = N'Beklemede';
GO

CREATE OR ALTER VIEW vw_BagislariListele
AS
SELECT *
FROM Bagislar;
GO

CREATE OR ALTER VIEW vw_BeklemedeBagislar
AS
SELECT *
FROM Bagislar
WHERE BagisDurumu = N'Beklemede';
GO

CREATE OR ALTER VIEW vw_KullanicilariListele
AS
SELECT *
FROM Kullanicilar;
GO

CREATE OR ALTER VIEW vw_VeterinerKullanicilar
AS
SELECT *
FROM Kullanicilar
WHERE KullaniciTipi = N'Veteriner';
GO

CREATE OR ALTER VIEW vw_HayvanFotograflari
AS
SELECT *
FROM HayvanFotograflari;
GO

CREATE OR ALTER VIEW vw_HayvanGuncellemeleri
AS
SELECT *
FROM HayvanGuncellemeleri;
GO

CREATE OR ALTER VIEW vw_MesajlariListele
AS
SELECT *
FROM Mesajlar;
GO

CREATE OR ALTER VIEW vw_KullaniciAdresleri
AS
SELECT *
FROM KullaniciAdresleri;
GO

CREATE OR ALTER VIEW vw_PetTaksi
AS
SELECT *
FROM PetTaksi;
GO

CREATE OR ALTER VIEW vw_YardimKampanyalari
AS
SELECT *
FROM YardimKampanyalari;
GO

CREATE OR ALTER VIEW vw_VeterinerKayitlari
AS
SELECT *
FROM VeterinerKayitlari;
GO

CREATE OR ALTER VIEW vw_SaglikDurumu
AS
SELECT *
FROM SaglikDurumu;
GO

USE mırmır;
GO

SELECT name
FROM sys.views
ORDER BY name;