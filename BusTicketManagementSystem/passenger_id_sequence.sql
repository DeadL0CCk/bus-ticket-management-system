-- Auto-assigned Passenger User ID sequence (3000+ range)
-- Run once on BusTicketingDB before using Passenger Sign Up.

SET ANSI_NULLS ON;
SET QUOTED_IDENTIFIER ON;
GO

IF OBJECT_ID('dbo.PassengerUserIdSeq', 'SO') IS NULL
BEGIN
    DECLARE @startValue INT;
    SELECT @startValue = ISNULL(MAX(user_id), 3000) + 1
    FROM dbo.USERS
    WHERE user_id >= 3000;

    IF @startValue < 3001
        SET @startValue = 3001;

    DECLARE @sql NVARCHAR(200) =
        N'CREATE SEQUENCE dbo.PassengerUserIdSeq AS INT START WITH '
        + CAST(@startValue AS NVARCHAR(20))
        + N' INCREMENT BY 1;';

    EXEC sp_executesql @sql;
END
GO
