USE [MSSQL_E05]
GO

-------------- [sp].[SubStoredProc] --------------
IF  EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[sp].[SubStoredProc]') AND type in (N'P', N'PC'))
  DROP PROCEDURE [sp].[SubStoredProc]
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
/*
==========================================================================================
Author:      Hans Michiels
Create date: 12-sep-2016
Description: Stored procedure that is called from [sp].[StoredProcGettingPace]. 
==========================================================================================
*/
CREATE PROCEDURE [sp].[SubStoredProc] 
AS
BEGIN
  WAITFOR DELAY '00:00:01'
END
GO

-------------- [sp].[StoredProcGettingPace] --------------
IF  EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[sp].[StoredProcGettingPace]') AND type in (N'P', N'PC'))
  DROP PROCEDURE [sp].[StoredProcGettingPace]
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
/*
==========================================================================================
Author:      Hans Michiels
Create date: 12-sep-2016
Description: Example of stored procedure that is using the stored procedure [sp].[GetPace]
              so that it is getting PACE (Protection Against Concurrent Executions).
==========================================================================================
*/
CREATE PROCEDURE [sp].[StoredProcGettingPace] 
AS
BEGIN
  SET NOCOUNT ON;
  --\
  ---) PACE (Protection Against Concurrent Executions) code
  --/
  DECLARE @PaceAction VARCHAR(8), @InsertDmRow BIT = 1
  WHILE 1 = 1
  BEGIN 
      EXECUTE [sp].[GetPace] 
        @StoredProcedureName = '[sp].[StoredProcGettingPace]',
        @WaitIfExecuted = 1,
        @PaceAction = @PaceAction OUTPUT,
        @InsertDmRow = @InsertDmRow,
        @EnableDebugMessages = 1;

      IF @PaceAction = 'RETURN' RETURN 0;
      IF @PaceAction = 'CONTINUE' BREAK;
      SET @InsertDmRow = 0;
  END

  --\
  ---) Stored procedure body
  --/
  DECLARE @message VARCHAR(500)
  -- Wait so that stored procedure has some considerable execution time.
  SELECT @message = CONVERT(VARCHAR(30), GETDATE(), 121) + ': Hello World'
  RAISERROR(@message, 0, 1) WITH NOWAIT;

  DECLARE @i INT = 0

  WHILE @i < 6
  BEGIN
      WAITFOR DELAY '00:00:01';
      EXEC [sp].[SubStoredProc];
      SET @i = @i + 1
  END

  SELECT @message = CONVERT(VARCHAR(30), GETDATE(), 121) + ': Goodbye ..'
  RAISERROR(@message, 0, 1) WITH NOWAIT;
END
GO
