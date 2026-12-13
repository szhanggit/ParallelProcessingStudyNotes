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
  @Time = TIMEFROMPARTS(DATEPART(HOUR, @Time), DATEPART(MINUTE, @Time), 0, 0, 3),
  @TimeString = RIGHT(CONVERT(VARCHAR(30), @Time, 121), 12)

RAISERROR(@TimeString, 0, 1) WITH NOWAIT;

WAITFOR TIME @TimeString;

EXECUTE [sp].[StoredProcUsingAppLockNoTran] @RaiseError = 1;
-- EXECUTE [sp].[StoredProcUsingAppLock] @RaiseError = 1;
GO


