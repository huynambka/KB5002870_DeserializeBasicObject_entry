using System.Globalization;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Server.Search.Upgrade;

[TargetSchemaVersion("16.0.51.0")]
internal class UpdatePolicyTagsSearchSettings : SearchSettingsDatabaseAction
{
	private const string managedPropertyName = "PolicyTags";

	public override string Description => string.Format(CultureInfo.InvariantCulture, "Updates the OOTB schema to upgrade {0} managed property.", new object[1] { "PolicyTags" });

	public override void Upgrade()
	{
		((SPAction)this).Log.DebugTag(18720034u, string.Format(CultureInfo.InvariantCulture, "Updates the OOTB schema to upgrade {0} managed property in the topology database '{1}'.", new object[2]
		{
			"PolicyTags",
			base.DatabaseSequence.SearchDatabase.FullName
		}));
		using OOTBSchemaDefinitionOSS oOTBSchemaDefinitionOSS = new OOTBSchemaDefinitionOSS(((SPDatabaseAction)this).SqlSession);
		oOTBSchemaDefinitionOSS.UpgradeManagedProperty("PolicyTags");
	}
}
