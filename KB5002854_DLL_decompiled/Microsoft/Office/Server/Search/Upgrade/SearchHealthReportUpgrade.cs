using System;
using System.Globalization;
using System.IO;
using Microsoft.Office.Server.Utilities;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Upgrade;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.Office.Server.Search.Upgrade;

[TargetSchemaVersion("14.0.5.0")]
internal class SearchHealthReportUpgrade : SiteAction
{
	public override string Description => "AdminReports library recreation";

	public override void Upgrade()
	{
		//IL_01c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01cf: Expected O, but got Unknown
		((SPAction)this).Log.InfoTag(2474372u, "Enter: SearchHealthReportUpgrade:Upgrade()");
		((SPAction)this).Log.InfoTag(2474373u, "SearchHealthReportUpgrade: get site");
		SPSite site = base.Site;
		if (site != null && site.WebApplication.IsAdministrationWebApplication)
		{
			((SPAction)this).Log.InfoTag(2474374u, "SearchHealthReportUpgrade: get root web");
			SPWeb rootWeb = site.RootWeb;
			if (rootWeb != null && rootWeb.WebTemplate.Equals("CENTRALADMIN", StringComparison.OrdinalIgnoreCase))
			{
				((SPAction)this).Log.InfoTag(2474375u, "SearchHealthReportUpgrade: try to get AdminReports list");
				SPList val = null;
				try
				{
					val = rootWeb.GetList("AdminReports");
				}
				catch (FileNotFoundException)
				{
					((SPAction)this).Log.InfoTag(2474376u, "SearchHealthReportUpgrade: AdminReports list not found");
				}
				catch (Exception ex2)
				{
					((SPAction)this).Log.InfoTag(2474377u, string.Format(CultureInfo.InvariantCulture, "SearchHealthReportUpgrade: exception while getting AdminReports list: {0}: {1}", new object[2]
					{
						ex2.GetType().ToString(),
						ex2.Message
					}));
					if (ex2.InnerException != null)
					{
						((SPAction)this).Log.InfoTag(2474378u, string.Format(CultureInfo.InvariantCulture, "SearchHealthReportUpgrade: inner exception while getting AdminReports list: {0}: {1}", new object[2]
						{
							ex2.InnerException.GetType().ToString(),
							ex2.InnerException.Message
						}));
					}
					((SPAction)this).Log.InfoTag(2474379u, string.Format(CultureInfo.InvariantCulture, "SearchHealthReportUpgrade: skip upgrading this site"));
					throw;
				}
				if (val != null)
				{
					((SPAction)this).Log.InfoTag(2474380u, "SearchHealthReportUpgrade: got AdminReports list");
					SPFolder rootFolder = val.RootFolder;
					SPFolderCollection subFolders = rootFolder.SubFolders;
					string text = "AdminReports/Search";
					foreach (SPFolder item in (SPBaseCollection)subFolders)
					{
						SPFolder val2 = item;
						if (string.Equals(val2.Url, text, StringComparison.OrdinalIgnoreCase))
						{
							string text2 = "AdminReports/" + SPUtility.GetLocalizedString("$Resources:Microsoft.Office.Server.Search,HealthReportSearchLibraryName;", (string)null, rootWeb.Language);
							if (!string.Equals(text, text2, StringComparison.OrdinalIgnoreCase))
							{
								val2.MoveTo(text2);
								((SPAction)this).Log.InfoTag(2474381u, "SearchHealthReportUpgrade: reports are moved to the folder '{0}'", new object[1] { text2 });
							}
							DeleteFileInFolder(val2, "CrawlProcessingPerActivity.aspx");
							DeleteFileInFolder(val2, "CrawlProcessingPerComponent.aspx");
							DeleteFileInFolder(val2, "CrawlQueue.aspx");
							DeleteFileInFolder(val2, "CrawlRatePerContentSource.aspx");
							DeleteFileInFolder(val2, "CrawlRatePerType.aspx");
							DeleteFileInFolder(val2, "CrawlStageTimePerItem.aspx");
							DeleteFileInFolder(val2, "QueryLatency.aspx");
							DeleteFileInFolder(val2, "QueryLatencyTrend.aspx");
							DeleteFileInFolder(val2, "SharePointBackendQueryLatency.aspx");
							break;
						}
					}
				}
				Guid guid = new Guid("E792E296-5D7F-47c7-9DFA-52EAE2104C3B");
				SPFeature val3 = site.Features[guid];
				if (val3 != null)
				{
					((SPAction)this).Log.InfoTag(2474382u, "SearchHealthReportUpgrade: delete OSearchHealthReports feature");
					site.Features.Remove(guid, true);
				}
				if (val != null)
				{
					((SPAction)this).Log.InfoTag(2474383u, "SearchHealthReportUpgrade: [re-]create OSearchHealthReports feature");
					site.Features.Add(guid, true);
				}
			}
			else
			{
				((SPAction)this).Log.InfoTag(2474384u, "SearchHealthReportUpgrade: not CENTRALADMIN-based site. Skip it");
			}
		}
		((SPAction)this).Log.InfoTag(2474385u, "Exit: SearchHealthReportUpgrade:Upgrade()");
	}

	private void DeleteFileInFolder(SPFolder reportFolder, string filename)
	{
		SPFile val = null;
		try
		{
			val = ContentIterator.GetFileInFolder(reportFolder, filename);
		}
		catch (ArgumentOutOfRangeException)
		{
			((SPAction)this).Log.InfoTag(2474386u, string.Format(CultureInfo.InvariantCulture, "SearchHealthReportUpgrade: File {0} not found.", new object[1] { filename }));
			return;
		}
		if (val != null)
		{
			val.Delete();
			((SPAction)this).Log.InfoTag(2474387u, string.Format(CultureInfo.InvariantCulture, "SearchHealthReportUpgrade: File {0} deleted.", new object[1] { filename }));
		}
	}
}
