-- Run once BEFORE using the hashed-password build.
-- Password hashes (~100 characters) do not fit narrow legacy columns.
-- Back up the database first. Existing plain-text passwords keep working and are
-- converted to hashes automatically on each admin's next successful login.
-- Note: if the column was NOT NULL, re-add the constraint afterwards.
ALTER TABLE TBLADMIN ALTER COLUMN Sifre NVARCHAR(200);
