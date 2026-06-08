using System.Globalization;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.Search.Upgrade;
using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Server.Search.Upgrade;

[TargetSchemaVersion("16.0.57.0")]
internal class EnableClassificationContextInSettingsDB : SearchSettingsDatabaseAction
{
	public override string Description => "Add 'ClassificationContext' managed property and 'TenantClassification' table";

	public override void Upgrade()
	{
		((SPAction)this).Log.DebugTag(19718742u, string.Format(CultureInfo.InvariantCulture, "{0} on database '{1}'.", new object[2]
		{
			((SPAction)this).Description,
			base.DatabaseSequence.SearchDatabase.FullName
		}));
		using OOTBSchemaDefinitionOSS oOTBSchemaDefinitionOSS = new OOTBSchemaDefinitionOSS(((SPDatabaseAction)this).SqlSession);
		((SPDatabaseAction)this).ExecuteSql(SearchSettingsSqlScripts.AddTenantClassificationTable);
		oOTBSchemaDefinitionOSS.UpgradeManagedProperty("ClassificationContext");
	}
}
