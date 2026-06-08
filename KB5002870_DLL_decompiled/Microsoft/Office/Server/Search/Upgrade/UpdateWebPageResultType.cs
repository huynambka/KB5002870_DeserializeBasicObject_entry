using System.Globalization;
using Microsoft.Search.Upgrade;
using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Server.Search.Upgrade;

[TargetSchemaVersion("15.0.222.0")]
internal class UpdateWebPageResultType : SearchAdminDatabaseAction
{
	public override string Description => "Update web page result type to use the web page display template";

	public override void Upgrade()
	{
		((SPAction)this).Log.DebugTag(2491404u, string.Format(CultureInfo.InvariantCulture, "Update web page result type to use the web page display template '{0}'.", new object[1] { base.DatabaseSequence.SearchDatabase.FullName }));
		((SPDatabaseAction)this).ExecuteSql(QueryPipelineSqlScripts.ProvisionOOBResultTypes);
	}
}
