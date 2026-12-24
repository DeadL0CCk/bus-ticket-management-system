-- Replace plain-text login passwords with salted PBKDF2-SHA256 hashes.
-- Safe to run more than once: rows that are already hashed are left unchanged.
-- Demo passwords keep the same values (admin123, sabit1, staff123, pass123).

SET ANSI_NULLS ON;
SET QUOTED_IDENTIFIER ON;
GO

UPDATE dbo.LOGINS SET password_hash = N'PBKDF2-SHA256$100000$cWy+oj4WIh7ridKTe8lBVQ==$8oVn5QtODKDa8bTTNS9DeDkeiY250mDr4LgO90zUGOQ=' WHERE user_id = 1001 AND password_hash = N'admin123';
UPDATE dbo.LOGINS SET password_hash = N'PBKDF2-SHA256$100000$qpWIDQyeR+4xVYbbBq3SMg==$PAlj2OM+UrOXQYcvlMU3hCwDHFl8RTZyE36m+Csna0Y=' WHERE user_id = 1002 AND password_hash = N'sabit1';
UPDATE dbo.LOGINS SET password_hash = N'PBKDF2-SHA256$100000$31mURiarjc9EqtaQEoOvPw==$Jzc51Lx8bvPNd6YFuHkonUL6+cOTBXYx6zWz1JUowLM=' WHERE user_id = 2001 AND password_hash = N'staff123';
UPDATE dbo.LOGINS SET password_hash = N'PBKDF2-SHA256$100000$6Xz80RMTpJCzicpNlDh3oQ==$Pxg4ilgL010UhhYQ6331f5fPPsGDf0Y9SNWJo66HG6k=' WHERE user_id = 3001 AND password_hash = N'pass123';
UPDATE dbo.LOGINS SET password_hash = N'PBKDF2-SHA256$100000$bBzqAm6Qab01t64RnIIlmg==$vVxP/WWZejOwya1tubdq4YQI1CqwFlT8rqb0SnFiMv0=' WHERE user_id = 3002 AND password_hash = N'pass123';
GO
