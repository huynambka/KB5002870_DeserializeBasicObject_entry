using System;

namespace Microsoft.SharePoint.Administration.AppDeployment
{
	// Token: 0x02000CD8 RID: 3288
	internal class DatabaseDeploymentConstants
	{
		// Token: 0x04004F07 RID: 20231
		public static string DatabaseCredentialsTargetAppId = "DatabaseCredentialsTargetAppId";

		// Token: 0x04004F08 RID: 20232
		public static string DbName = "DbName";

		// Token: 0x04004F09 RID: 20233
		public static string DbAdminName = "DbAdminName";

		// Token: 0x04004F0A RID: 20234
		public static string DbServerPublicHost = "DbServerPublicHost";

		// Token: 0x04004F0B RID: 20235
		public static string ServerReferenceId = "ServerReferenceId";

		// Token: 0x04004F0C RID: 20236
		public static string SqlAzureConnectionString = "SqlAzureConnectionString";

		// Token: 0x04004F0D RID: 20237
		public static string TempDatabaseName = "TempDatabaseName";

		// Token: 0x04004F0E RID: 20238
		public static string UpgradeDatabaseName = "UpgradeDatabaseName";

		// Token: 0x04004F0F RID: 20239
		public static int CreateCopySleepTime = 5000;

		// Token: 0x04004F10 RID: 20240
		public static Guid DatabaseColdStorageWorkItemType = new Guid("01A76DBF-3F5A-4713-A410-1C34AFB8CC11");

		// Token: 0x04004F11 RID: 20241
		public static Guid AccessOrphanAppDetectionWorkItemType = new Guid("2C971C68-D003-48B8-B3BB-D9A352882642");

		// Token: 0x04004F12 RID: 20242
		public static Guid AccessPackageAppWorkItemType = new Guid("3A835052-EF65-4DC8-B796-4386A3176D11");

		// Token: 0x04004F13 RID: 20243
		public static Guid AccessMoveTenantWorkItemType = new Guid("197FB8A5-952E-4665-AB06-8C7D5DA61A7B");

		// Token: 0x04004F14 RID: 20244
		public static Guid AccessMoveTenantAppWorkItemType = new Guid("D3077155-B005-4F31-9F06-9259E10F9068");

		// Token: 0x04004F15 RID: 20245
		public static Guid AccessTenantMoveRemoveDbWorkItemType = new Guid("86241090-AC84-4EC0-B0B4-D7DD0E25318A");

		// Token: 0x04004F16 RID: 20246
		public static Guid AccessExportToSharePointListWorkItemType = new Guid("025BF89F-249E-45C4-B42B-8C2A2934302E");
	}
}
