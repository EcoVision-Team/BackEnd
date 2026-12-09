-- Apply this once to an existing SQL Server database before deploying the
-- RowVersion concurrency checks in the refresh-token entities.
ALTER TABLE dbo.StudentRefreshTokens
    ADD RowVersion rowversion;

ALTER TABLE dbo.AdminRefreshTokens
    ADD RowVersion rowversion;
