using System.Globalization;
using Microsoft.Search.Upgrade;
using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Server.Search.Upgrade;

[TargetSchemaVersion("16.0.18.0")]
internal class RecreateMssCrawlURLTVF : SearchGathererDatabaseAction
{
	public override string Description => "RecreateMssCrawlURLTVF";

	public override void Upgrade()
	{
		((SPAction)this).Log.DebugTag(22107840u, string.Format(CultureInfo.InvariantCulture, "RecreateMssCrawlURLTVF '{0}' {1}", new object[2]
		{
			base.DatabaseSequence.SearchDatabase.FullName,
			SearchGathererSqlScripts.RecreateMssCrawlURLTVF
		}));
		((SPDatabaseAction)this).ExecuteSql(SearchGathererSqlScripts.RecreateMssCrawlURLTVF);
	}
}
