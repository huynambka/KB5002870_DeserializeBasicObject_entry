using System.Globalization;

namespace Microsoft.SharePoint.Upgrade;

[TargetSchemaVersion("15.0.15.0")]
internal class CleanUpTvpArrayLicenseCompositeKeys : AppManagementServiceDatabaseAction
{
	private const string sqlstr = "\r\n            IF EXISTS (SELECT * FROM sysobjects WHERE id = object_id(N'[dbo].[' + N'proc_AM_GetManageableAppLicensesForProductIds' + N']') AND type = 'P') \r\n                DROP PROCEDURE [dbo].[proc_AM_GetManageableAppLicensesForProductIds]\r\n\r\n            IF  EXISTS (SELECT * FROM sys.types st JOIN sys.schemas ss ON st.schema_id = ss.schema_id WHERE st.name = N'tvpArrayLicenseCompositeKeys' AND ss.name = N'dbo')\r\n                DROP TYPE [dbo].[tvpArrayLicenseCompositeKeys]\r\n            ";

	public override string Description => "Cleanup tvpArrayLicenseCompositeKeys";

	public override void Upgrade()
	{
		base.Log.DebugTag(2458202u, string.Format(CultureInfo.InvariantCulture, "Running upgrade action to cleanup tvpArrayLicenseCompositeKeys"));
		ExecuteDataDefinitionMethod(SqlSession, "\r\n            IF EXISTS (SELECT * FROM sysobjects WHERE id = object_id(N'[dbo].[' + N'proc_AM_GetManageableAppLicensesForProductIds' + N']') AND type = 'P') \r\n                DROP PROCEDURE [dbo].[proc_AM_GetManageableAppLicensesForProductIds]\r\n\r\n            IF  EXISTS (SELECT * FROM sys.types st JOIN sys.schemas ss ON st.schema_id = ss.schema_id WHERE st.name = N'tvpArrayLicenseCompositeKeys' AND ss.name = N'dbo')\r\n                DROP TYPE [dbo].[tvpArrayLicenseCompositeKeys]\r\n            ");
	}
}
