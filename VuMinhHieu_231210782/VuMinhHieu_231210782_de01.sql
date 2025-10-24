-- DuongVanHao_221090088_vmhede01.sql
-- Create database and table vmhComputer for project vmhMsvDe01 (LocalDB)
CREATE DATABASE vmh_msv_de01;
GO

USE vmh_msv_de01;
GO

CREATE TABLE vmhComputer (
    vmhComId INT IDENTITY(1,1) PRIMARY KEY,
    vmhComName NVARCHAR(200) NOT NULL,
    vmhComPrice DECIMAL(18,2) NOT NULL,
    vmhComImage NVARCHAR(500) NULL,
    vmhComStatus BIT NOT NULL DEFAULT 1
);

-- Sample data
INSERT INTO vmhComputer (vmhComName, vmhComPrice, vmhComImage, vmhComStatus) VALUES
('Dell Inspiron 15', 1200.00, '/images/dell_inspiron.jpg', 1),
('HP Pavilion 14', 950.50, '/images/hp_pavilion.jpg', 1),
('Contestant PC - Duong Van Hao', 1500.00, '/images/contestant_duongvanhao.jpg', 1);
GO
