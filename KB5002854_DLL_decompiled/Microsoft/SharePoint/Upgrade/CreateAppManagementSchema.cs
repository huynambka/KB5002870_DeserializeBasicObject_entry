using System.IO;
using Microsoft.SharePoint.Administration;

namespace Microsoft.SharePoint.Upgrade;

[TargetSchemaVersion("16.0.1.0")]
internal class CreateAppManagementSchema : SPAppManagementExtensionUpgradeAction
{
	public override string Description => "Provision appmngext.sql file in [am] schema.";

	public override void Upgrade()
	{
		using StreamReader sqlReader = SPAppManagementExtension.GetFullSchemaStreamReader("Template\\sql\\appmngextstart.sql");
		ExecuteSql(sqlReader, 0);
	}
}
