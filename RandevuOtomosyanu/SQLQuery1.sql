CREATE TABLE Tbl_Hastalar (
    HastaID INT PRIMARY KEY IDENTITY(1,1),
    HastaAd VARCHAR(30) NOT NULL,
    HastaSoyad VARCHAR(30) NOT NULL,
    HastaTC CHAR(11) UNIQUE NOT NULL,
    HastaTelefon VARCHAR(15),
    HastaSifre VARCHAR(20) NOT NULL,
    HastaCinsiyet VARCHAR(10)
);
GO

CREATE TABLE Tbl_Doktorlar (
    DoktorID INT PRIMARY KEY IDENTITY(1,1),
    DoktorAd VARCHAR(30) NOT NULL,
    DoktorSoyad VARCHAR(30) NOT NULL,
    DoktorBrans VARCHAR(30) NOT NULL,
    DoktorTC CHAR(11) UNIQUE NOT NULL,
    DoktorSifre VARCHAR(20) NOT NULL
);
GO


INSERT INTO Tbl_Doktorlar (DoktorAd, DoktorSoyad, DoktorBrans, DoktorTC, DoktorSifre)
VALUES('Ayaz Erdem', 'Ateş', 'Genel Cerrahi', '11111111112', '1234');
INSERT INTO Tbl_Doktorlar (DoktorAd, DoktorSoyad, DoktorBrans, DoktorTC, DoktorSifre)
VALUES('Hasan', 'Balcı', 'Kardiyoloji', '11111111113', '1234');
INSERT INTO Tbl_Doktorlar (DoktorAd, DoktorSoyad, DoktorBrans, DoktorTC, DoktorSifre)
VALUES('Pınar', 'Ağademir', 'Kulak Burun Boğaz', '11111111114', '1234');
INSERT INTO Tbl_Doktorlar (DoktorAd, DoktorSoyad, DoktorBrans, DoktorTC, DoktorSifre)
VALUES('İlayda', 'Karagöz', 'Nöroloji', '11111111115', '1234');
INSERT INTO Tbl_Doktorlar (DoktorAd, DoktorSoyad, DoktorBrans, DoktorTC, DoktorSifre)
VALUES('Sakın', 'Can', 'Dermatoloji', '11111111116', '1234');
INSERT INTO Tbl_Doktorlar (DoktorAd, DoktorSoyad, DoktorBrans, DoktorTC, DoktorSifre)
VALUES('Mehmet', 'Öz', 'Dahiliye', '11111111117', '1234');
INSERT INTO Tbl_Doktorlar (DoktorAd, DoktorSoyad, DoktorBrans, DoktorTC, DoktorSifre)
VALUES('Elif', 'Boz', 'Göğüs Hastalıkları', '11111111118', '1234');
INSERT INTO Tbl_Doktorlar (DoktorAd, DoktorSoyad, DoktorBrans, DoktorTC, DoktorSifre)
VALUES('Yasemin', 'Yıldız', 'Üroloji', '11111111119', '1234');
INSERT INTO Tbl_Doktorlar (DoktorAd, DoktorSoyad, DoktorBrans, DoktorTC, DoktorSifre)
VALUES('Hasan', 'Mellah', 'Göz Hastalıkları', '11111111110', '1234');
INSERT INTO Tbl_Doktorlar (DoktorAd, DoktorSoyad, DoktorBrans, DoktorTC, DoktorSifre)
VALUES('Zeynep', 'Özlü', 'Psikiyatri', '11111111121', '1234');
INSERT INTO Tbl_Doktorlar (DoktorAd, DoktorSoyad, DoktorBrans, DoktorTC, DoktorSifre)
VALUES('Mehmet Ali ', 'Kalkar', 'Genel Cerrahi', '11111111122', '1234');
INSERT INTO Tbl_Doktorlar (DoktorAd, DoktorSoyad, DoktorBrans, DoktorTC, DoktorSifre)
VALUES('Haluk', 'Şahin', 'Dermatoloji', '11111111123', '1234');
INSERT INTO Tbl_Doktorlar (DoktorAd, DoktorSoyad, DoktorBrans, DoktorTC, DoktorSifre)
VALUES('Mehmet Efe', 'Çay', 'Kulak Burun Boğaz', '11111111124', '1234');
INSERT INTO Tbl_Doktorlar (DoktorAd, DoktorSoyad, DoktorBrans, DoktorTC, DoktorSifre)
VALUES('Emre', 'Memiş', 'Göz Hastalıkları', '11111111125', '1234');





CREATE TABLE Tbl_Randevular (
    Randevuid INT IDENTITY(1,1) PRIMARY KEY,
    RandevuTarih VARCHAR(10),
    RandevuSaat VARCHAR(5),
    RandevuBrans VARCHAR(30),
    RandevuDoktor VARCHAR(30),
    RandevuDurum BIT DEFAULT 0,
    HastaTC CHAR(11),
    HastaSikayet VARCHAR(250)
);


SELECT * FROM Tbl_Randevular ;
SELECT * FROM Tbl_Doktorlar ;
SELECT * FROM Tbl_Hastalar ;