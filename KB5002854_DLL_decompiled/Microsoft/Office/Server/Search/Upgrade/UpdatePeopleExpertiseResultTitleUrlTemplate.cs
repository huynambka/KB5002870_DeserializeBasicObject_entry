using System.Globalization;
using Microsoft.Search.Upgrade;
using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Server.Search.Upgrade;

[TargetSchemaVersion("15.0.161.0")]
internal class UpdatePeopleExpertiseResultTitleUrlTemplate : SearchAdminDatabaseAction
{
	public override string Description => "Updates the Result Title Url template for People Expertise Result Block ";

	public override void Upgrade()
	{
		((SPAction)this).Log.DebugTag(2457617u, string.Format(CultureInfo.InvariantCulture, "Updates the Result Title Url template for People Expertise Result Block in database '{0}'.", new object[1] { base.DatabaseSequence.SearchDatabase.FullName }));
		((SPDatabaseAction)this).ExecuteSql(QueryPipelineSqlScripts.UpdatePeopleExpertiseResultTitleUrlTemplate);
	}
}
