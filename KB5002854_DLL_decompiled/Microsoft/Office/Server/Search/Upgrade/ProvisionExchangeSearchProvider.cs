using System.Globalization;
using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Server.Search.Upgrade;

[TargetSchemaVersion("16.0.13.0")]
internal class ProvisionExchangeSearchProvider : SearchAdminDatabaseAction
{
	public override string Description => "Provision Exchange Search Provider";

	public override void Upgrade()
	{
		((SPAction)this).Log.DebugTag(4543952u, string.Format(CultureInfo.InvariantCulture, "{0} on database '{1}'.", new object[2]
		{
			((SPAction)this).Description,
			base.DatabaseSequence.SearchDatabase.FullName
		}));
		SchemaSqlScripts.ProvisionExchangeSearchProvider(((SPDatabaseAction)this).SqlSession);
	}
}
