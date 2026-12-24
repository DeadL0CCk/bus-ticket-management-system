-- Boarding Check-in & Passenger Manifest migration
-- Run this script once on BusTicketingDB before using the Boarding & Manifest form.

SET ANSI_NULLS ON;
SET QUOTED_IDENTIFIER ON;
GO

IF COL_LENGTH('dbo.TICKET', 'boarded_at') IS NULL
BEGIN
    ALTER TABLE dbo.TICKET ADD boarded_at DATETIME2(0) NULL;
END
GO

IF COL_LENGTH('dbo.TICKET', 'boarded_by') IS NULL
BEGIN
    ALTER TABLE dbo.TICKET ADD boarded_by INT NULL;
END
GO

IF NOT EXISTS (SELECT 1 FROM sys.foreign_keys WHERE name = 'FK_TICKET_BoardedBy')
BEGIN
    ALTER TABLE dbo.TICKET ADD CONSTRAINT FK_TICKET_BoardedBy
        FOREIGN KEY (boarded_by) REFERENCES dbo.USERS(user_id);
END
GO

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = 'IX_TICKET_Trip_Boarding' AND object_id = OBJECT_ID('dbo.TICKET'))
BEGIN
    CREATE INDEX IX_TICKET_Trip_Boarding ON dbo.TICKET (trip_id, status)
        INCLUDE (seat_id, passenger_id, boarded_at, boarded_by);
END
GO
