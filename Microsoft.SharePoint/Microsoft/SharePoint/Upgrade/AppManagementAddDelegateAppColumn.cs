using System;
using System.Globalization;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x020030D2 RID: 12498
	[TargetSchemaVersion("15.0.27.0")]
	internal class AppManagementAddDelegateAppColumn : AppManagementServiceDatabaseAction
	{
		// Token: 0x17009B7D RID: 39805
		// (get) Token: 0x0601E421 RID: 123937 RVA: 0x00A7838F File Offset: 0x00A7658F
		public override string Description
		{
			get
			{
				return "Adding column for delegate app on FC AM_AppPrincipals table.";
			}
		}

		// Token: 0x0601E422 RID: 123938 RVA: 0x00A78398 File Offset: 0x00A76598
		public override void Upgrade()
		{
			base.Log.DebugTag(2458245U, string.Format(CultureInfo.InvariantCulture, "Adding coloumns for App attribution FC.", new object[0]));
			base.ExecuteDataDefinitionMethod(this.SqlSession, AppManagementAddDelegateAppColumn.s_sqlDropProcedure);
			base.ExecuteDataDefinitionMethod(this.SqlSession, AppManagementAddDelegateAppColumn.s_sqlCreateProcedure);
			base.ExecuteDataDefinitionMethod(this.SqlSession, AppManagementAddDelegateAppColumn.s_sqlGrantPermission);
		}

		// Token: 0x040192F6 RID: 103158
		private static string s_sqlDropProcedure = "\r\nIF NOT EXISTS (SELECT * FROM sysobjects join syscolumns on sysobjects.id = syscolumns.id\r\n    WHERE sysobjects.name='AM_AppPrincipals' and syscolumns.name = 'DelegateAppPartitionKey')\r\nBEGIN\r\n    ALTER TABLE [dbo].[AM_AppPrincipals] ADD DelegateAppPartitionKey varbinary(529) NULL\r\n    IF EXISTS (SELECT TOP 1 1 FROM sys.objects WHERE object_id = object_id(N'[dbo].[TVF_AM_AppPrincipals_CompositePartitionKey]') AND type = 'IF')\r\n        EXEC sys.sp_refreshsqlmodule 'TVF_AM_AppPrincipals_CompositePartitionKey'\r\n    IF EXISTS (SELECT TOP 1 1 FROM sys.objects WHERE object_id = object_id(N'[dbo].[TVF_AM_AppPrincipals_UpdHoldLock_CompositePartitionKey]') AND type = 'IF')\r\n        EXEC sys.sp_refreshsqlmodule 'TVF_AM_AppPrincipals_UpdHoldLock_CompositePartitionKey'\r\n    IF EXISTS (SELECT TOP 1 1 FROM sys.objects WHERE object_id = object_id(N'[dbo].[TVF_AM_AppPrincipals_UpdLock_CompositePartitionKey]') AND type = 'IF')\r\n        EXEC sys.sp_refreshsqlmodule 'TVF_AM_AppPrincipals_UpdLock_CompositePartitionKey'\r\nEND\r\n\r\nIF EXISTS (SELECT * FROM sysobjects WHERE id = object_id(N'[dbo].[proc_ScaleOutInsertAM_AppPrincipals]') AND type = 'P') \r\nBEGIN\r\n    DROP PROCEDURE [dbo].[proc_ScaleOutInsertAM_AppPrincipals]\r\nEND\r\n\r\nIF EXISTS (SELECT TOP 1 1 FROM sys.types WHERE name='tvpScaleOutInsertAM_AppPrincipals')\r\nBEGIN\r\n    DROP TYPE [dbo].[tvpScaleOutInsertAM_AppPrincipals]\r\nEND\r\nCREATE TYPE [dbo].[tvpScaleOutInsertAM_AppPrincipals] AS TABLE (\r\n    [CompositePartitionKey] varbinary(529),\r\n    [Title] nvarchar(255),\r\n    [RedirectUrl] nvarchar(255),\r\n    [Realm] nvarchar(4000),\r\n    [Flag] int,\r\n    [AppInstanceId] uniqueidentifier,\r\n    [DeploymentData] nvarchar(max),\r\n    [DelegateAppPartitionKey] varbinary(529)\r\n)\r\nGRANT EXECUTE ON TYPE::[dbo].[tvpScaleOutInsertAM_AppPrincipals] TO [SPReadOnly]\r\nGRANT EXECUTE ON TYPE::[dbo].[tvpScaleOutInsertAM_AppPrincipals] TO [SPDataAccess]\r\n";

		// Token: 0x040192F7 RID: 103159
		private static string s_sqlCreateProcedure = "\r\nCREATE PROCEDURE [dbo].[proc_ScaleOutInsertAM_AppPrincipals]\r\n    @Data tvpScaleOutInsertAM_AppPrincipals READONLY,\r\n    @Upper bit,\r\n    @ChangingSubRangePoint varbinary(529),\r\n    @InitialRangeStart varbinary(529),\r\n    @InitialRangeEnd varbinary(529),\r\n    @ErrorCode int OUTPUT\r\nAS\r\n    SET NOCOUNT ON\r\n    SET @ErrorCode = 0;\r\n    IF (@Upper = 0)\r\n    BEGIN\r\n        IF NOT EXISTS (SELECT 1 FROM DataRange\r\n            WHERE ((@InitialRangeStart IS NULL AND RangeStart IS NULL) OR @InitialRangeStart = RangeStart) AND\r\n                ((@InitialRangeEnd IS NULL AND RangeEnd IS NULL) OR @InitialRangeEnd = RangeEnd) AND\r\n                LowerSubRangeMode = 2 AND\r\n                dbo.[fn_CompareRangePoints](LowerSubRangePoint, @ChangingSubRangePoint) = 0)\r\n        BEGIN\r\n            SET @ErrorCode = -3;\r\n            GOTO On_Error;\r\n        END\r\n    END\r\n    ELSE\r\n    BEGIN\r\n        IF NOT EXISTS (SELECT 1 FROM DataRange\r\n            WHERE ((@InitialRangeStart IS NULL AND RangeStart IS NULL) OR @InitialRangeStart = RangeStart) AND\r\n                ((@InitialRangeEnd IS NULL AND RangeEnd IS NULL) OR @InitialRangeEnd = RangeEnd) AND\r\n                UpperSubRangeMode = 2 AND\r\n                dbo.[fn_CompareRangePoints](UpperSubRangePoint, @ChangingSubRangePoint) = 0)\r\n        BEGIN\r\n            SET @ErrorCode = -3;\r\n            GOTO On_Error;\r\n        END\r\n    END\r\n    INSERT INTO AM_AppPrincipals(CompositePartitionKey, Title, RedirectUrl, Realm, Flag, AppInstanceId, DeploymentData, DelegateAppPartitionKey)\r\n    SELECT CompositePartitionKey, Title, RedirectUrl, Realm, Flag, AppInstanceId, DeploymentData, DelegateAppPartitionKey FROM @Data;\r\nON_ERROR:\r\n";

		// Token: 0x040192F8 RID: 103160
		private static string s_sqlGrantPermission = "\r\nGRANT EXECUTE ON [dbo].[proc_ScaleOutInsertAM_AppPrincipals] TO [SPDataAccess]\r\n";
	}
}
