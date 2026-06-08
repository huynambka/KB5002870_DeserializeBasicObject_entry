using System.Globalization;

namespace Microsoft.SharePoint.Upgrade;

[TargetSchemaVersion("15.0.19.0")]
internal class ChangesForTestLicenseIntroduction : AppManagementServiceDatabaseAction
{
	private const string AddNewColumnToLicensesTable = "\r\n                ALTER TABLE [dbo].[AM_Licenses] \r\n                ADD\r\n                    [IsTestLicense] bit NOT NULL DEFAULT 0;\r\n            ";

	public override string Description => "Changes required by the introduction of the test licenses";

	public override void Upgrade()
	{
		base.Log.DebugTag(2458207u, string.Format(CultureInfo.InvariantCulture, "Adding the column IsTestLicense to the table AM_Licenses."));
		ExecuteDataDefinitionMethod(SqlSession, "\r\n                ALTER TABLE [dbo].[AM_Licenses] \r\n                ADD\r\n                    [IsTestLicense] bit NOT NULL DEFAULT 0;\r\n            ");
	}
}
