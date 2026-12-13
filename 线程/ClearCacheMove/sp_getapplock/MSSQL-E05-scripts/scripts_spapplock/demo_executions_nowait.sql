USE [MSSQL_E05]
GO
--\
---) This script is copied and executed from different query windows.
---) To ensure that the stored procedure executions start at the same time,
---) the WAITFOR TIME command is used.
--/
DECLARE @Time DATETIME2(3) 
DECLARE @TimeString VARCHAR(30)

-- Make sure I have enough time to start 4 queries before this minute passes by.
WHILE DATEPART(SECOND, GETDATE()) > 50 
BEGIN
  SET @TimeString = NULL;
END

SELECT 
  @Time = DATEADD(minute, 1, GETDATE()),
  @Time = TIMEFROMPARTS(DATEPART(HOUR, @Time), DATEPART(MINUTE, @Time), 0, 5, 3),
  @TimeString = RIGHT(CONVERT(VARCHAR(30), @Time, 121), 12)

RAISERROR(@TimeString, 0, 1) WITH NOWAIT;

WAITFOR TIME @TimeString;


SELECT xst.objectid, der.*, xst.*
FROM 
    sys.dm_exec_requests der
CROSS APPLY 
    sys.dm_exec_sql_text(der.sql_handle) xst
JOIN 
    dbo.udm_storedproc_executions x
    ON x.[session_id] = der.[session_id]
    AND x.[start_time] = der.[start_time]
    AND x.[connection_id] = der.[connection_id]
    AND x.[task_address] = der.[task_address]
WHERE 
    der.[sql_handle] is not null
    AND x.[object_id] = OBJECT_ID('[sp].[StoredProcUsingAppLockNoTran]', 'P')
ORDER BY 
    der.[start_time] ASC,
    der.[session_id] ASC

    