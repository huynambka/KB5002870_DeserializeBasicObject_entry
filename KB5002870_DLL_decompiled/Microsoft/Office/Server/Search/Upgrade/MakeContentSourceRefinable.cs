using System.Globalization;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Server.Search.Upgrade;

[TargetSchemaVersion("16.0.100.0")]
internal class MakeContentSourceRefinable : SearchAdminDatabaseAction
{
	private const string managedPropertyName = "ContentSource";

	public override string Description => string.Format(CultureInfo.InvariantCulture, "Upgrade {0} managed property to be refinable.", new object[1] { "ContentSource" });

	public override void Upgrade()
	{
		((SPAction)this).Log.DebugTag(18952386u, string.Format(CultureInfo.InvariantCulture, "Upgrade {0} managed property to be refinable in the database '{1}'.", new object[2]
		{
			"ContentSource",
			base.DatabaseSequence.SearchDatabase.FullName
		}));
		using OOTBSchemaDefinitionOSS oOTBSchemaDefinitionOSS = new OOTBSchemaDefinitionOSS(((SPDatabaseAction)this).SqlSession);
		oOTBSchemaDefinitionOSS.UpgradeManagedProperty("ContentSource");
	}
}
