DECLARE @BACKUP INT;

SELECT @BACKUP=percent_complete
	FROM sys.dm_exec_requests 
	WHERE command in ('BACKUP DATABASE') AND DB_NAME(database_id) = {0};

IF @BACKUP IS NOT NULL
	SELECT @BACKUP / 2;
ELSE
	DECLARE @RESTORE INT;
	SELECT @RESTORE=percent_complete
		FROM sys.dm_exec_requests 
		WHERE command in ('RESTORE DATABASE') AND DB_NAME(database_id) = {1};
	IF @RESTORE IS NOT NULL
		SELECT 50 + @BACKUP / 2;
	ELSE
		IF EXISTS (SELECT [name] FROM [sys].[databases] WHERE [name] = {1})
			SELECT 100;
		ELSE
			SELECT 0;

