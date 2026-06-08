using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.SecureStoreService.Server.Upgrade;

[TargetSchemaVersion("16.0.4.0")]
internal class SecureStoreServiceDatabaseExtentionReencryptionProcedureUpgrader : SecureStoreServiceDatabaseExtensionUpgradeAction
{
	public override string Description => "Update the proc_sss_PublishSecondaryTables procedure.";

	public override void Upgrade()
	{
		string text = "\r\nSET ANSI_NULLS ON\r\nGO\r\nSET QUOTED_IDENTIFIER ON\r\nGO\r\n\r\nDECLARE @schema_name varchar(5)\r\nSET @schema_name = 'sss'\r\n\r\nIF NOT EXISTS (SELECT o.name \r\n               FROM sys.objects as o, sys.schemas as s\r\n               WHERE o.type = 'p' AND o.schema_id = s.schema_id AND\r\n                     o.name = 'proc_sss_PublishSecondaryTables' AND s.name = @schema_name)\r\nBEGIN\r\n    EXEC('CREATE PROCEDURE ' + @schema_name + '.proc_sss_PublishSecondaryTables as raiserror(''Empty Stored Procedure!!'', 16, 1) with seterror')\r\n    IF (@@ERROR = 0)\r\n        PRINT 'Successfully created empty stored procedure proc_sss_PublishSecondaryTables'\r\n    ELSE\r\n    BEGIN\r\n        PRINT 'FAILED to create stored procedure proc_sss_PublishSecondaryTables.'\r\n    END\r\nEND\r\nGO\r\n\r\nALTER  PROCEDURE sss.proc_sss_PublishSecondaryTables\r\nAS\r\nSET NOCOUNT OFF\r\n\r\nBEGIN\r\n\r\n    UPDATE sss.SSSApplicationGroupClaim\r\n        SET\r\n            ClaimValueHash = SSSApplicationGroupClaim_Secondary.ClaimValueHash\r\n        FROM sss.SSSApplicationGroupClaim_Secondary\r\n        WHERE SSSApplicationGroupClaim_Secondary.ClaimsId = SSSApplicationGroupClaim.ClaimsId\r\n\r\n    TRUNCATE TABLE sss.SSSApplicationGroupClaim_Secondary\r\n\r\n    UPDATE sss.SSSApplicationTicketRedeemerClaim\r\n        SET\r\n            ClaimValueHash = SSSApplicationTicketRedeemerClaim_Secondary.ClaimValueHash\r\n        FROM sss.SSSApplicationTicketRedeemerClaim_Secondary\r\n        WHERE SSSApplicationTicketRedeemerClaim_Secondary.ClaimsId = SSSApplicationTicketRedeemerClaim.ClaimsId\r\n\r\n    TRUNCATE TABLE sss.SSSApplicationTicketRedeemerClaim_Secondary\r\n\r\n    UPDATE sss.SSSCredentials\r\n        SET\r\n            Credentials = SSSCredentials_Secondary.Credentials\r\n        FROM sss.SSSCredentials_Secondary\r\n        WHERE SSSCredentials_Secondary.CredentialsId = SSSCredentials.CredentialsId\r\n\r\n    TRUNCATE TABLE sss.SSSCredentials_Secondary\r\n\r\nEND\r\n\r\nGO\r\n";
		((SPDatabaseAction)this).ExecuteSql(text);
	}
}
