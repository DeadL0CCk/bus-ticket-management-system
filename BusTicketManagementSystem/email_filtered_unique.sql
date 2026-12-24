-- Registration email rule:
-- replace the unfiltered unique constraint/index on USERS.email with a filtered
-- unique index so many passengers can leave email blank (NULL).
-- Safe to run more than once on BusTicketingDB.

SET ANSI_NULLS ON;
SET QUOTED_IDENTIFIER ON;
GO

-- 1. Drop any existing unfiltered UNIQUE constraint or unique index on USERS.email.
DECLARE @dropSql NVARCHAR(400) = N'';

SELECT @dropSql = @dropSql + CASE
        WHEN i.is_unique_constraint = 1 THEN N'ALTER TABLE dbo.USERS DROP CONSTRAINT ' + QUOTENAME(i.name) + N'; '
        WHEN i.name <> 'UQ_Users_Email' THEN N'DROP INDEX ' + QUOTENAME(i.name) + N' ON dbo.USERS; '
        ELSE N''
    END
FROM sys.indexes i
INNER JOIN sys.index_columns ic ON ic.object_id = i.object_id AND ic.index_id = i.index_id
INNER JOIN sys.columns c ON c.object_id = ic.object_id AND c.column_id = ic.column_id
WHERE i.object_id = OBJECT_ID('dbo.USERS')
  AND i.is_unique = 1
  AND i.is_primary_key = 0
  AND i.has_filter = 0
  AND c.name = 'email';

IF LEN(@dropSql) > 0
    EXEC sp_executesql @dropSql;
GO

-- 2. Create the filtered unique index. Non-blank emails must still be unique.
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE object_id = OBJECT_ID('dbo.USERS') AND name = 'UQ_Users_Email')
BEGIN
    CREATE UNIQUE NONCLUSTERED INDEX [UQ_Users_Email] ON [dbo].[USERS]
    (
        [email] ASC
    )
    WHERE ([email] IS NOT NULL)
    WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, IGNORE_DUP_KEY = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY];
END
GO
