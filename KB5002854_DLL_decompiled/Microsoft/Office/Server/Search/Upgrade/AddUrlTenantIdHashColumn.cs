using System.Globalization;
using Microsoft.Search.Upgrade;
using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Server.Search.Upgrade;

[TargetSchemaVersion("15.0.22.0")]
internal class AddUrlTenantIdHashColumn : SearchLinksDatabaseAction
{
	public override string Description => "Add new UrlTenantIdHash column in the LinkStore database";

	public override void Upgrade()
	{
		((SPAction)this).Log.DebugTag(6412382u, string.Format(CultureInfo.InvariantCulture, "Adding new UrlTenantIdHash column in database '{0}'.", new object[1] { base.DatabaseSequence.SearchDatabase.FullName }));
		((SPDatabaseAction)this).ExecuteSql(SearchLinksSqlScripts.AddUrlTenantIdHashColumn);
	}
}
