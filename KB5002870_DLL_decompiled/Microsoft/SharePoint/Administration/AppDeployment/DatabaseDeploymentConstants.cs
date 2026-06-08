using System;

namespace Microsoft.SharePoint.Administration.AppDeployment;

internal class DatabaseDeploymentConstants
{
	public static string DatabaseCredentialsTargetAppId = "DatabaseCredentialsTargetAppId";

	public static string DbName = "DbName";

	public static string DbAdminName = "DbAdminName";

	public static string DbServerPublicHost = "DbServerPublicHost";

	public static string ServerReferenceId = "ServerReferenceId";

	public static string SqlAzureConnectionString = "SqlAzureConnectionString";

	public static string TempDatabaseName = "TempDatabaseName";

	public static string UpgradeDatabaseName = "UpgradeDatabaseName";

	public static int CreateCopySleepTime = 5000;

	public static Guid DatabaseColdStorageWorkItemType = new Guid("01A76DBF-3F5A-4713-A410-1C34AFB8CC11");

	public static Guid AccessOrphanAppDetectionWorkItemType = new Guid("2C971C68-D003-48B8-B3BB-D9A352882642");

	public static Guid AccessPackageAppWorkItemType = new Guid("3A835052-EF65-4DC8-B796-4386A3176D11");

	public static Guid AccessMoveTenantWorkItemType = new Guid("197FB8A5-952E-4665-AB06-8C7D5DA61A7B");

	public static Guid AccessMoveTenantAppWorkItemType = new Guid("D3077155-B005-4F31-9F06-9259E10F9068");

	public static Guid AccessTenantMoveRemoveDbWorkItemType = new Guid("86241090-AC84-4EC0-B0B4-D7DD0E25318A");

	public static Guid AccessExportToSharePointListWorkItemType = new Guid("025BF89F-249E-45C4-B42B-8C2A2934302E");
}
