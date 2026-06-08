DECLARE @SessionID smallint
DECLARE @SQL nvarchar(1000)

DECLARE my_cursor CURSOR FOR
	SELECT session_id
	FROM sys.dm_exec_sessions
	WHERE login_name = {0}

OPEN my_cursor

FETCH NEXT FROM my_cursor
INTO @SessionID

WHILE @@FETCH_STATUS = 0
BEGIN
	SET @SQL = 'KILL ' + CAST(@SessionID as varchar(4))
	EXEC (@SQL)
	FETCH NEXT FROM my_cursor
	INTO @SessionID
END

CLOSE my_cursor
DEALLOCATE my_cursor

GO

DROP LOGIN {1};

GO

