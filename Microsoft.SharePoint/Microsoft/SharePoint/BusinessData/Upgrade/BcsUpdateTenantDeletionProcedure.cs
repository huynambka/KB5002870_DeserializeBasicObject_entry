using System;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Upgrade;

namespace Microsoft.SharePoint.BusinessData.Upgrade
{
	// Token: 0x020030E1 RID: 12513
	[TargetSchemaVersion("16.0.2.0")]
	internal class BcsUpdateTenantDeletionProcedure : BdcDatabaseExtensionUpgradeAction
	{
		// Token: 0x17009B90 RID: 39824
		// (get) Token: 0x0601E44D RID: 123981 RVA: 0x00A78780 File Offset: 0x00A76980
		public override string Description
		{
			get
			{
				return "Update the proc_ar_DeleteDataBySiteSubscriptionId procedure.";
			}
		}

		// Token: 0x0601E44E RID: 123982 RVA: 0x00A78788 File Offset: 0x00A76988
		public override void Upgrade()
		{
			string text = "\r\n                ALTER Procedure [bcs].[proc_ar_DeleteDataBySiteSubscriptionId](\r\n                    @SiteSubscriptionId UniqueIdentifier\r\n                )\r\n                AS\r\n                BEGIN\r\n                    BEGIN TRANSACTION\r\n\r\n                    DECLARE @tmpTable TABLE (ID Int NOT NULL)\r\n\r\n                    INSERT @tmpTable SELECT Id FROM [AR_MetadataObject] WHERE PartitionId = @SiteSubscriptionId\r\n                    IF(@@Error <> 0) GOTO ON_ERROR\r\n\r\n                    -- Before cascade delete we need to first clean those may break the deletion:\r\n                    -- 1) Delete data without cascade option\r\n                    -- 2) Check those nullable foreign key columns, and set to NULL\r\n\r\n                    DELETE T1 FROM [AR_DefaultValue] AS T1 INNER JOIN @tmpTable AS T2 ON T1.MethodInstanceId = T2.ID -- Ignore TypeDescriptorId\r\n                    IF(@@Error <> 0) GOTO ON_ERROR\r\n\r\n                    UPDATE T1 SET T1.EntityId = NULL FROM [AR_AssociationMember]              AS T1 INNER JOIN @tmpTable AS T2 ON T1.AssociationId = T2.ID\r\n                    IF(@@Error <> 0) GOTO ON_ERROR\r\n                    UPDATE T1 SET T1.AssociationId = NULL FROM [AR_AssociationReference]      AS T1 INNER JOIN @tmpTable AS T2 ON T1.AssociationGroupId = T2.ID\r\n                    IF(@@Error <> 0) GOTO ON_ERROR\r\n                    UPDATE T1 SET T1.ReturnTypeDescriptorId = NULL FROM [AR_MethodInstance]   AS T1 INNER JOIN @tmpTable AS T2 ON T1.Id = T2.ID\r\n                    IF(@@Error <> 0) GOTO ON_ERROR\r\n                    UPDATE T1 SET T1.ParentTypeDescriptorId = NULL FROM [AR_TypeDescriptor]   AS T1 INNER JOIN @tmpTable AS T2 ON T1.Id = T2.ID\r\n                    IF(@@Error <> 0) GOTO ON_ERROR\r\n\r\n                    -- Delete main objects in cascade way\r\n                    DELETE T1 FROM [AR_MetadataObject] AS T1 INNER JOIN @tmpTable AS T2 ON T1.Id = T2.ID\r\n                    IF(@@Error <> 0) GOTO ON_ERROR\r\n\r\n                    -- Done\r\n                    COMMIT TRANSACTION\r\n                    RETURN\r\n\r\n                    ON_ERROR:\r\n                    ROLLBACK TRANSACTION\r\n                END\r\n            ";
			base.ExecuteSql(text);
			ULS.SendTraceTag(7906655U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.High, "Upgrade BCS to 16.0.2.0: called BcsUpdateTenantDeletionProcedure.");
		}
	}
}
