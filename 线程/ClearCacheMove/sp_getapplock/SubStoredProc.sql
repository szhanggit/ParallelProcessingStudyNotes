

-------------- [sp].[StoredProcUsingAppLock] --------------
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[SubStoredProc]') AND type in (N'P', N'PC'))
  DROP PROCEDURE [SubStoredProc]
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
/*
==========================================================================================
Author: Hans Michiels
Create date: 5-oct-2016
Description: Example of stored procedure that is using sp_getapplock by using a transaction.
==========================================================================================
*/
CREATE PROCEDURE [SubStoredProc]
AS
BEGIN
  SET NOCOUNT ON;
  WAITFOR DELAY '00:00:05';
END
GO



