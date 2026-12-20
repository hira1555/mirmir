USE mırmır;
GO

SELECT
    HayvanID,
    HayvanAdi,
    Tur,
    Irk,
    Sehir,
    Sahiplendirmedurumu
FROM Hayvanlar
WHERE ISNULL(SahiplendirmeDurumu, '') <> N'Sahiplendirildi';

SELECT
    HayvanID,
    HayvanAdi,
    Tur,
    Irk,
    Sehir,
    SahiplendirmeDurumu
FROM Hayvanlar;


SELECT *
FROM Hayvanlar
WHERE Sehir = N'Burdur';

SELECT
    HayvanID,
    HayvanAdi,
    Tur,
    Irk,
    Sehir
FROM Hayvanlar
WHERE Tur = N'kedi';

SELECT
    TalepID,
    KullaniciID,
    HayvanID,
    TalepTarihi,
    TalepDurumu
FROM SahiplenmeTalepleri;

SELECT *
FROM SahiplenmeTalepleri
WHERE TalepDurumu = N'Beklemede';

SELECT *
FROM SahiplenmeTalepleri
WHERE TalepDurumu = N'Onaylandi';

SELECT *
FROM SahiplenmeTalepleri
WHERE TalepDurumu = N'Reddedildi';

SELECT
    BagisID,
    KullaniciID,
    KampanyaID,
    BagisMiktari,
    Birim,
    BagisDurumu
FROM Bagislar;

SELECT *
FROM Bagislar
WHERE BagisDurumu = N'Beklemede';

SELECT
    KullaniciID,
    AdSoyad,
    KullaniciTipi
FROM Kullanicilar;

SELECT *
FROM Kullanicilar
WHERE KullaniciTipi = N'Veteriner';

SELECT *
FROM HayvanFotograflari;

SELECT *
FROM HayvanGuncellemeleri;

SELECT
    MesajID,
    GonderenID,
    AliciID,
    MesajIcerigi,
    GonderimTarihi,
    Okundu,
    MesajDurumu
FROM Mesajlar;

SELECT *
FROM KullaniciAdresleri;

SELECT *
FROM PetTaksi;

SELECT *
FROM YardimKampanyalari;

SELECT *
FROM VeterinerKayitlari;

SELECT *
FROM SaglikDurumu;

SELECT *
FROM Bagislar
WHERE KullaniciID = 4;

SELECT TOP 1
    KullaniciID,
    SUM(BagisMiktari) AS ToplamBagis
FROM Bagislar
WHERE Birim = N'TL'
GROUP BY KullaniciID
ORDER BY SUM(BagisMiktari) DESC;

SELECT TOP 1
    HayvanID,
    COUNT(*) AS TalepSayisi
FROM SahiplenmeTalepleri
GROUP BY HayvanID
ORDER BY COUNT(*) DESC;

SELECT
    Sehir,
    COUNT(*) AS HayvanSayisi
FROM Hayvanlar
GROUP BY Sehir
ORDER BY COUNT(*) DESC;

SELECT
    H.HayvanID,
    H.HayvanAdi,
    COUNT(S.TalepID) AS TalepSayisi
FROM Hayvanlar H
LEFT JOIN SahiplenmeTalepleri S
    ON H.HayvanID = S.HayvanID
GROUP BY H.HayvanID, H.HayvanAdi
ORDER BY TalepSayisi DESC;

SELECT
    SUM(BagisMiktari) AS ToplamBagis
FROM Bagislar
WHERE Birim = N'TL';

SELECT
    H.HayvanID,
    H.HayvanAdi,
    V.*
FROM Hayvanlar H
INNER JOIN VeterinerKayitlari V
    ON H.HayvanID = V.HayvanID
ORDER BY H.HayvanID;

SELECT
    KullaniciID,
    SUM(BagisMiktari) AS ToplamBagis
FROM Bagislar
WHERE Birim = N'TL'
GROUP BY KullaniciID
ORDER BY ToplamBagis DESC;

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

SELECT
    SahiplendirmeDurumu,
    COUNT(*) AS HayvanSayisi
FROM Hayvanlar
GROUP BY SahiplendirmeDurumu;

SELECT
    MesajID,
    GonderenID,
    AliciID,
    MesajIcerigi,
    GonderimTarihi
FROM Mesajlar
WHERE Okundu = 0;

SELECT
    H.HayvanID,
    H.HayvanAdi,
    COUNT(V.HayvanID) AS VeterinerKayitSayisi
FROM Hayvanlar H
LEFT JOIN VeterinerKayitlari V
    ON H.HayvanID = V.HayvanID
GROUP BY H.HayvanID, H.HayvanAdi
ORDER BY VeterinerKayitSayisi DESC;

