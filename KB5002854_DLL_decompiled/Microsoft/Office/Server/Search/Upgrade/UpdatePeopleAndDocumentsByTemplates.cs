using System.Globalization;
using Microsoft.Search.Upgrade;
using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Server.Search.Upgrade;

[TargetSchemaVersion("15.0.199.0")]
internal class UpdatePeopleAndDocumentsByTemplates : SearchAdminDatabaseAction
{
	public override string Description => "Updates the query and result action templates for People and Documents By query rules";

	public override void Upgrade()
	{
		((SPAction)this).Log.DebugTag(2457683u, string.Format(CultureInfo.InvariantCulture, "Updates the query and result action templates for People and Documents By query rules in database '{0}'.", new object[1] { base.DatabaseSequence.SearchDatabase.FullName }));
		((SPDatabaseAction)this).ExecuteSql(QueryPipelineSqlScripts.UpdatePeopleAndDocumentsByQueryTemplate);
		((SPDatabaseAction)this).ExecuteSql(QueryPipelineSqlScripts.UpdatePeopleAndDocumentsByResultTitleUrlTemplate);
	}
}
