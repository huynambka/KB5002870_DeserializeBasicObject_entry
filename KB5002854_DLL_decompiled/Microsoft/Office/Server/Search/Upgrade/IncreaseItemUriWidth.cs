using System.Globalization;
using Microsoft.Search.Upgrade;
using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Server.Search.Upgrade;

[TargetSchemaVersion("15.0.4.0")]
internal class IncreaseItemUriWidth : SearchAnalyticsReportingDatabaseAction
{
	public override string Description => "Increase the ItemUri width from 2000 to 4000 characters";

	public override void Upgrade()
	{
		((SPAction)this).Log.DebugTag(17847127u, string.Format(CultureInfo.InvariantCulture, "Increasing the ItemUri widths from 2000 to 4000 characters in database '{0}'.", new object[1] { base.DatabaseSequence.SearchDatabase.FullName }));
		((SPDatabaseAction)this).ExecuteSql(SearchAnalyticsReportingSqlScripts.SearchReportsDataIncreaseItemUriWidth);
		((SPDatabaseAction)this).ExecuteSql(SearchAnalyticsReportingSqlScripts.AnalyticsItemDataIncreaseItemUriWidth);
		((SPDatabaseAction)this).ExecuteSql(SearchAnalyticsReportingSqlScripts.RecsItemDataIncreaseItemUriWidth);
		((SPDatabaseAction)this).ExecuteSql(SearchAnalyticsReportingSqlScripts.Drop_proc_ScaleOutInsertAnalyticsItemData);
		((SPDatabaseAction)this).ExecuteSql(SearchAnalyticsReportingSqlScripts.Drop_proc_ScaleOutInsertRecsItemData);
		((SPDatabaseAction)this).ExecuteSql(SearchAnalyticsReportingSqlScripts.Drop_proc_ScaleOutInsertSearchReportsData);
		((SPDatabaseAction)this).ExecuteSql(SearchAnalyticsReportingSqlScripts.DropTvpScaleOutInsertAnalyticsItemData);
		((SPDatabaseAction)this).ExecuteSql(SearchAnalyticsReportingSqlScripts.DropTvpScaleOutInsertRecsItemData);
		((SPDatabaseAction)this).ExecuteSql(SearchAnalyticsReportingSqlScripts.DropTvpScaleOutInsertSearchReportsData);
		((SPDatabaseAction)this).ExecuteSql(SearchAnalyticsReportingSqlScripts.CreateTvpScaleOutInsertAnalyticsItemData);
		((SPDatabaseAction)this).ExecuteSql(SearchAnalyticsReportingSqlScripts.CreateTvpScaleOutInsertRecsItemData);
		((SPDatabaseAction)this).ExecuteSql(SearchAnalyticsReportingSqlScripts.CreateTvpScaleOutInsertSearchReportsData);
		((SPDatabaseAction)this).ExecuteSql(SearchAnalyticsReportingSqlScripts.Create_proc_ScaleOutInsertAnalyticsItemData);
		((SPDatabaseAction)this).ExecuteSql(SearchAnalyticsReportingSqlScripts.Create_proc_ScaleOutInsertRecsItemData);
		((SPDatabaseAction)this).ExecuteSql(SearchAnalyticsReportingSqlScripts.Create_proc_ScaleOutInsertSearchReportsData);
	}
}
