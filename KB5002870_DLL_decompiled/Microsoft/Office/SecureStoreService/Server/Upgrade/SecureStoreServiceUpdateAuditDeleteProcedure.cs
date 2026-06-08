using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.SecureStoreService.Server.Upgrade;

[TargetSchemaVersion("16.0.3.0")]
internal class SecureStoreServiceUpdateAuditDeleteProcedure : SecureStoreServiceDatabaseExtensionUpgradeAction
{
	public override string Description => "Update the proc_sss_DeleteAuditRecords procedure.";

	public override void Upgrade()
	{
		string text = "\r\nSET ANSI_NULLS ON\r\nGO\r\nSET QUOTED_IDENTIFIER ON\r\nGO\r\n\r\nDECLARE @schema_name varchar(5)\r\nSET @schema_name = 'sss'\r\n\r\nIF NOT EXISTS (SELECT o.name \r\n               FROM sys.objects as o, sys.schemas as s\r\n               WHERE o.type = 'p' AND o.schema_id = s.schema_id AND\r\n                     o.name = 'proc_sss_DeleteAuditRecords' AND s.name = @schema_name)\r\nBEGIN\r\n    EXEC('CREATE PROCEDURE ' + @schema_name + '.proc_sss_DeleteAuditRecords as raiserror(''Empty Stored Procedure!!'', 16, 1) with seterror')\r\n    IF (@@ERROR = 0)\r\n        PRINT 'Successfully created empty stored procedure proc_sss_DeleteAuditRecords'\r\n    ELSE\r\n    BEGIN\r\n        PRINT 'FAILED to create stored procedure proc_sss_DeleteAuditRecords.'\r\n    END\r\nEND\r\nGO\r\n\r\nALTER  PROCEDURE sss.proc_sss_DeleteAuditRecords\r\n\r\n@PurgeAuditDays int\r\n\r\nAS\r\nSET NOCOUNT OFF\r\n\r\nDECLARE @Days int\r\nDECLARE @TotalDeleted bigint\r\nDECLARE @PurgeDate date\r\nDECLARE @Deleted int\r\n\r\nSET @Days = @PurgeAuditDays\r\nSET @TotalDeleted = 0\r\nSET @PurgeDate = DATEADD(day, -@Days, getutcdate())\r\nSET @Deleted = 1\r\n\r\nWHILE @Deleted > 0\r\nBEGIN\r\n    BEGIN TRANSACTION\r\n        DELETE TOP (100000)\r\n        FROM SSSAudit\r\n        WHERE \r\n            SSSAudit.AuditDateTime < @PurgeDate\r\n        \r\n        SET @Deleted = @@ROWCOUNT\r\n        SET @TotalDeleted += @Deleted\r\n    COMMIT TRANSACTION\r\n    WAITFOR DELAY '00:00:01'\r\nEND\r\n\r\nSET NOCOUNT ON\r\n\r\nRETURN @TotalDeleted\r\nGO\r\nSET QUOTED_IDENTIFIER OFF \r\nGO\r\n";
		((SPDatabaseAction)this).ExecuteSql(text);
	}
}
