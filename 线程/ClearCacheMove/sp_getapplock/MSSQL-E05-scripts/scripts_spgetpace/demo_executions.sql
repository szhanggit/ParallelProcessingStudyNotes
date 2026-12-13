USE [MSSQL_E05]
GO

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
    AND x.[object_id] = OBJECT_ID('[sp].[StoredProcGettingPace]', 'P')
ORDER BY 
    der.[start_time] ASC,
    der.[session_id] ASC
