using System.Globalization;

namespace Microsoft.SharePoint.Upgrade;

[TargetSchemaVersion("16.0.1.0")]
internal class CreateGlobalSchema : SPGlobalExtensionUpgradeAction
{
	public override string Description => "Create the [global] schema.";

	public override void Upgrade()
	{
		ExecuteSql(string.Format(CultureInfo.InvariantCulture, "IF NOT EXISTS (SELECT * FROM sys.schemas WHERE name = '{0}') EXEC('CREATE SCHEMA {0}')", new object[1] { "global" }));
	}
}
