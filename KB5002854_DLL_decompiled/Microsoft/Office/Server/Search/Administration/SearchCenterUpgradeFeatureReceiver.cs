using System;
using System.Text.RegularExpressions;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Utilities;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Publishing.Internal;

namespace Microsoft.Office.Server.Search.Administration;

internal sealed class SearchCenterUpgradeFeatureReceiver : SPFeatureReceiver
{
	public override void FeatureActivated(SPFeatureReceiverProperties properties)
	{
		//IL_00be: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c5: Expected O, but got Unknown
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Expected O, but got Unknown
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Invalid comparison between Unknown and I4
		ULS.SendTraceTag(1372682u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "Activating SearchCenterUpgrade feature...");
		try
		{
			if (properties == null)
			{
				return;
			}
			SPFeature feature = properties.Feature;
			if (feature == null)
			{
				return;
			}
			object parent = feature.Parent;
			SPWeb val = (SPWeb)((parent is SPWeb) ? parent : null);
			if (val == null)
			{
				return;
			}
			Guid guid = new Guid("{A1C08CD7-CA3E-42bd-9CBC-E45BAEAED17F}");
			foreach (SPList item in (SPBaseCollection)val.Lists)
			{
				SPList val2 = item;
				if (val2 == null || (int)val2.BaseTemplate != 301)
				{
					continue;
				}
				ULS.SendTraceTag(1372683u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "Found tabs list '{0}'", "<PII list.RootFolder.ServerRelativeUrl>");
				foreach (SPListItem item2 in (SPBaseCollection)val2.Items)
				{
					SPListItem val3 = item2;
					if (val3 != null)
					{
						string strA = null;
						try
						{
							strA = val3[guid] as string;
						}
						catch (Exception ex)
						{
							ULS.SendTraceTag(1372684u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "Getting page field failed: {0}", ex);
						}
						if (string.Compare(strA, "default.aspx", StringComparison.OrdinalIgnoreCase) == 0)
						{
							val3[guid] = "14/default.aspx";
							ULS.SendTraceTag(1372685u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "Changing page to '{0}'...", val3[guid]);
							((SPItem)val3).Update();
						}
						else if (string.Compare(strA, "advanced.aspx", StringComparison.OrdinalIgnoreCase) == 0)
						{
							val3[guid] = "14/advanced.aspx";
							ULS.SendTraceTag(1372686u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "Changing page to '{0}'...", val3[guid]);
							((SPItem)val3).Update();
						}
						else if (string.Compare(strA, "results.aspx", StringComparison.OrdinalIgnoreCase) == 0)
						{
							val3[guid] = "14/results.aspx";
							ULS.SendTraceTag(1372687u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "Changing page to '{0}'...", val3[guid]);
							((SPItem)val3).Update();
						}
						else if (string.Compare(strA, "peopleresults.aspx", StringComparison.OrdinalIgnoreCase) == 0)
						{
							val3[guid] = "14/peopleresults.aspx";
							ULS.SendTraceTag(1372688u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "Changing page to '{0}'...", val3[guid]);
							((SPItem)val3).Update();
						}
					}
				}
			}
			SPEventReceiverDefinition val4 = null;
			try
			{
				SPWeb val5 = val.Site.OpenWeb(val.ID);
				try
				{
					val4 = FeatureUtility.EnsureRemoved(typeof(PublishingWebEventReceiver), (SPEventReceiverType)3, val5.EventReceivers);
				}
				finally
				{
					((IDisposable)val5)?.Dispose();
				}
				string pagesListName = PageUtility.GetPagesListName(val);
				if (string.IsNullOrWhiteSpace(pagesListName))
				{
					return;
				}
				SPWeb val6 = val.Site.OpenWeb(val.ID);
				try
				{
					SPFolder folder = val6.GetFolder(pagesListName);
					if (folder != null && folder.Exists)
					{
						FeatureUtility.Ensure14Folder(folder);
						UpgradePage(val6, folder, SearchFeaturesUtility.ConcatUrls(pagesListName, "default.aspx"), SearchFeaturesUtility.ConcatUrls(pagesListName, "14/default.aspx"), "_catalogs/masterpage/searchmain.aspx,", "_catalogs/masterpage/14/searchmain.aspx,");
						UpgradePage(val6, folder, SearchFeaturesUtility.ConcatUrls(pagesListName, "results.aspx"), SearchFeaturesUtility.ConcatUrls(pagesListName, "14/results.aspx"), "_catalogs/masterpage/searchresults.aspx,", "_catalogs/masterpage/14/searchresults.aspx,");
						UpgradePage(val6, folder, SearchFeaturesUtility.ConcatUrls(pagesListName, "advanced.aspx"), SearchFeaturesUtility.ConcatUrls(pagesListName, "14/advanced.aspx"), "_catalogs/masterpage/advancedsearchlayout.aspx,", "_catalogs/masterpage/14/advancedsearchlayout.aspx,");
						UpgradePage(val6, folder, SearchFeaturesUtility.ConcatUrls(pagesListName, "people.aspx"), "_catalogs/masterpage/searchmain.aspx,", "_catalogs/masterpage/14/searchmain.aspx,");
						UpgradePage(val6, folder, SearchFeaturesUtility.ConcatUrls(pagesListName, "peopleresults.aspx"), SearchFeaturesUtility.ConcatUrls(pagesListName, "14/peopleresults.aspx"), "_catalogs/masterpage/peoplesearchresults.aspx,", "_catalogs/masterpage/14/peoplesearchresults.aspx,");
					}
				}
				finally
				{
					((IDisposable)val6)?.Dispose();
				}
			}
			finally
			{
				if (val4 != null)
				{
					SPWeb val7 = val.Site.OpenWeb(val.ID);
					try
					{
						FeatureUtility.EnsureAdded(val4, val7.EventReceivers);
					}
					finally
					{
						((IDisposable)val7)?.Dispose();
					}
				}
			}
		}
		catch (Exception ex2)
		{
			ULS.SendTraceTag(1372689u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Unexpected, "Activation failed: {0}", ex2);
		}
	}

	private void UpgradePage(SPWeb web, SPFolder baseFolder, string pageUrl, string layoutPage, string backupLayoutPage)
	{
		SPFile file = FeatureUtility.GetFile(web, pageUrl);
		if (file != null)
		{
			FeatureUtility.EnsureCheckedOut(file);
			FixPublishingPageLayout(file, layoutPage, backupLayoutPage);
			FeatureUtility.FixWebparts(file, baseFolder);
			FeatureUtility.EnsureApproved(file);
		}
	}

	private void UpgradePage(SPWeb web, SPFolder baseFolder, string pageUrl, string backupPageUrl, string layoutPage, string backupLayoutPage)
	{
		SPFile file = FeatureUtility.GetFile(web, backupPageUrl);
		if (file != null)
		{
			ULS.SendTraceTag(1372690u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "Backup file '{0}' already exists. Skipping...", "<PII backupFile.ServerRelativeUrl>");
			return;
		}
		SPFile file2 = FeatureUtility.GetFile(web, pageUrl);
		if (file2 != null)
		{
			FeatureUtility.EnsureCheckedOut(file2);
			FixPublishingPageLayout(file2, layoutPage, backupLayoutPage);
			FeatureUtility.FixWebparts(file2, baseFolder);
			FeatureUtility.EnsureApproved(file2);
			FeatureUtility.CopyFile(web, pageUrl, backupPageUrl);
			file = FeatureUtility.GetFile(web, backupPageUrl);
			FeatureUtility.EnsureApproved(file);
			ULS.SendTraceTag(1372691u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "Deleting original file '{0}'...", "<PII file.ServerRelativeUrl>");
			file2.Delete();
		}
	}

	private void FixPublishingPageLayout(SPFile file, string layoutPage, string backupLayoutPage)
	{
		if (file != null)
		{
			string text = file.Properties["PublishingPageLayout"] as string;
			if (Regex.IsMatch(text, layoutPage, RegexOptions.IgnoreCase | RegexOptions.Compiled | RegexOptions.CultureInvariant))
			{
				string text2 = Regex.Replace(text, layoutPage, backupLayoutPage, RegexOptions.IgnoreCase | RegexOptions.Compiled | RegexOptions.CultureInvariant);
				file.Properties["PublishingPageLayout"] = text2;
				ULS.SendTraceTag(1372692u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "Updating PublishingPageLayout for file '{0}' from '{1}' to '{2}'...", "<PII file.ServerRelativeUrl>", text, text2);
				file.Update();
			}
		}
	}
}
