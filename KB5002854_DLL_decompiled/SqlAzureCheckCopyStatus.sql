DECLARE @PROGRESS INT;
SELECT @PROGRESS=percent_complete FROM sys.dm_database_copies
	WHERE database_id = DB_ID({0});

IF @PROGRESS IS NOT NULL
	SELECT @PROGRESS;
ELSE
	IF ((SELECT state_desc FROM sys.databases WHERE name = {0}) = 'ONLINE')
		SELECT 100;
	ELSE
		SELECT 0;

