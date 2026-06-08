using System.Globalization;
using Microsoft.Search.Upgrade;
using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Server.Search.Upgrade;

[TargetSchemaVersion("15.0.25.0")]
internal class SharePointSourceQueryTransform : SearchAdminDatabaseAction
{
	public override string Description => "Add Query Transform for SharePoint Source";

	public override void Upgrade()
	{
		((SPAction)this).Log.DebugTag(2455576u, string.Format(CultureInfo.InvariantCulture, "Add Query Transform for SharePoint Source in database '{0}'.", new object[1] { base.DatabaseSequence.SearchDatabase.FullName }));
		((SPDatabaseAction)this).ExecuteSql(QueryPipelineSqlScripts.GetSharePointSourceQueryTransformProvisioningScript());
	}
}
