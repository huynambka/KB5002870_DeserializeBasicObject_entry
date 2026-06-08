using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Upgrade;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.Office.Server.Search.Upgrade;

[TargetSchemaVersion("14.0.6.0")]
internal class SearchHealthReportB2RTMUpgrade : SiteAction
{
	private static HashSet<string> ReportFiles = new HashSet<string>(StringComparer.OrdinalIgnoreCase) { "CrawlProcessingPerActivity.aspx", "CrawlProcessingPerComponent.aspx", "CrawlQueue.aspx", "CrawlRatePerContentSource.aspx", "CrawlRatePerType.aspx", "QueryLatency.aspx", "QueryLatencyTrend.aspx", "SharePointBackendQueryLatency.aspx" };

	public override string Description => "Beta2 -> RTM AdminReports library upgrade";

	public override void Upgrade()
	{
		//IL_021a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0221: Expected O, but got Unknown
		((SPAction)this).Log.InfoTag(2474388u, "Enter: SearchHealthReportB2RTMUpgrade:Upgrade()");
		((SPAction)this).Log.InfoTag(2474389u, "SearchHealthReportB2RTMUpgrade: get site");
		SPSite site = base.Site;
		if (site != null && site.WebApplication.IsAdministrationWebApplication)
		{
			((SPAction)this).Log.InfoTag(2474390u, "SearchHealthReportB2RTMUpgrade: get root web");
			SPWeb rootWeb = site.RootWeb;
			if (rootWeb != null && rootWeb.WebTemplate != null && rootWeb.WebTemplate.Equals("CENTRALADMIN", StringComparison.OrdinalIgnoreCase))
			{
				((SPAction)this).Log.InfoTag(2474391u, "SearchHealthReportB2RTMUpgrade: try to get AdminReports list");
				SPList val = null;
				try
				{
					val = rootWeb.GetList("AdminReports");
				}
				catch (FileNotFoundException)
				{
					((SPAction)this).Log.InfoTag(2474392u, "SearchHealthReportB2RTMUpgrade: AdminReports list not found");
				}
				catch (Exception ex2)
				{
					((SPAction)this).Log.InfoTag(2474393u, string.Format(CultureInfo.InvariantCulture, "SearchHealthReportB2RTMUpgrade: exception while getting AdminReports list: {0}: {1}", new object[2]
					{
						ex2.GetType().ToString(),
						ex2.Message
					}));
					if (ex2.InnerException != null)
					{
						((SPAction)this).Log.InfoTag(2474394u, string.Format(CultureInfo.InvariantCulture, "SearchHealthReportB2RTMUpgrade: inner exception while getting AdminReports list: {0}: {1}", new object[2]
						{
							ex2.InnerException.GetType().ToString(),
							ex2.InnerException.Message
						}));
					}
					((SPAction)this).Log.InfoTag(2474395u, string.Format(CultureInfo.InvariantCulture, "SearchHealthReportB2RTMUpgrade: skip upgrading this site"));
					throw;
				}
				if (val != null)
				{
					((SPAction)this).Log.InfoTag(2474396u, "SearchHealthReportB2RTMUpgrade: got AdminReports list");
					SPFolder rootFolder = val.RootFolder;
					if (rootFolder == null)
					{
						((SPAction)this).Log.InfoTag(2474397u, "SearchHealthReportB2RTMUpgrade: no root folder, exit");
						return;
					}
					SPFolderCollection subFolders = rootFolder.SubFolders;
					if (subFolders == null)
					{
						((SPAction)this).Log.InfoTag(2474398u, "SearchHealthReportB2RTMUpgrade: no subfolders, exit");
						return;
					}
					string b = "AdminReports/" + SPUtility.GetLocalizedString("$Resources:Microsoft.Office.Server.Search,HealthReportSearchLibraryName;", (string)null, rootWeb.Language);
					foreach (SPFolder item in (SPBaseCollection)subFolders)
					{
						SPFolder val2 = item;
						if (string.Equals(val2.Url, b, StringComparison.OrdinalIgnoreCase))
						{
							RemoveReports(val2);
							break;
						}
					}
				}
				Guid guid = new Guid("E792E296-5D7F-47c7-9DFA-52EAE2104C3B");
				SPFeature val3 = site.Features[guid];
				if (val3 != null)
				{
					((SPAction)this).Log.InfoTag(2474399u, "SearchHealthReportB2RTMUpgrade: delete OSearchHealthReports feature");
					site.Features.Remove(guid, true);
				}
				if (val != null)
				{
					((SPAction)this).Log.InfoTag(2474400u, "SearchHealthReportB2RTMUpgrade: [re-]create OSearchHealthReports feature");
					site.Features.Add(guid, true);
				}
			}
			else
			{
				((SPAction)this).Log.InfoTag(2474401u, "SearchHealthReportB2RTMUpgrade: not CENTRALADMIN-based site. Skip it");
			}
		}
		((SPAction)this).Log.InfoTag(2474402u, "Exit: SearchHealthReportB2RTMUpgrade:Upgrade()");
	}

	private bool RemoveReports(SPFolder folder)
	{
		bool flag = false;
		for (int num = ((SPBaseCollection)folder.Files).Count - 1; num >= 0; num--)
		{
			SPFile val = folder.Files[num];
			if (ReportFiles.Contains(val.Name))
			{
				((SPAction)this).Log.InfoTag(2474403u, string.Format(CultureInfo.InvariantCulture, "SearchHealthReportB2RTMUpgrade: Found health report: {0} in folder {1}.", new object[2] { val.Name, folder.Name }));
				bool flag2 = false;
				try
				{
					val.Delete();
				}
				catch (Exception ex)
				{
					((SPAction)this).Log.InfoTag(2474432u, string.Format(CultureInfo.InvariantCulture, "SearchHealthReportB2RTMUpgrade: Failed to delete file {0}: {1}.", new object[2] { val.Name, ex.Message }));
					flag2 = true;
				}
				if (!flag2)
				{
					((SPAction)this).Log.InfoTag(2474433u, string.Format(CultureInfo.InvariantCulture, "SearchHealthReportB2RTMUpgrade: File {0} deleted.", new object[1] { val.Name }));
					flag = true;
				}
			}
		}
		if (flag)
		{
			folder.Update();
		}
		for (int num2 = ((SPBaseCollection)folder.SubFolders).Count - 1; num2 >= 0; num2--)
		{
			if (!RemoveReports(folder.SubFolders[num2]))
			{
				continue;
			}
			if (((SPBaseCollection)folder.SubFolders[num2].Files).Count == 0 && ((SPBaseCollection)folder.SubFolders[num2].SubFolders).Count == 0)
			{
				((SPAction)this).Log.InfoTag(2474434u, string.Format(CultureInfo.InvariantCulture, "SearchHealthReportB2RTMUpgrade: Delete empty folder {0}.", new object[1] { folder.SubFolders[num2].Name }));
				bool flag3 = false;
				string name = folder.SubFolders[num2].Name;
				try
				{
					folder.SubFolders[num2].Delete();
				}
				catch (Exception ex2)
				{
					((SPAction)this).Log.InfoTag(2474435u, string.Format(CultureInfo.InvariantCulture, "SearchHealthReportB2RTMUpgrade: Failed to delete folder {0}: {1}.", new object[2] { name, ex2.Message }));
					flag3 = true;
				}
				if (flag3)
				{
					continue;
				}
				((SPAction)this).Log.InfoTag(2474436u, string.Format(CultureInfo.InvariantCulture, "SearchHealthReportB2RTMUpgrade: Folder {0} is deleted.", new object[1] { name }));
				folder.Update();
			}
			flag = true;
		}
		return flag;
	}
}
