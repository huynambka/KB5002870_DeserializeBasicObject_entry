using System;
using System.Collections.Generic;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.Office.Server.Search.Administration;

internal sealed class SearchWebPartsFeatureReceiver : SPFeatureReceiver
{
	private static readonly string[] OldWebparts = new string[17]
	{
		"VisualBestBet.dwp", "AdvancedSearchBox.dwp", "SearchBox.dwp", "SearchCoreResults.webpart", "searchsummary.dwp", "searchstats.dwp", "searchpaging.dwp", "SearchBestBets.webpart", "SearchActionLinks.webpart", "TopAnswer.webpart",
		"SummaryResults.webpart", "Refinement.webpart", "DualChineseSearch.dwp", "QuerySuggestions.webpart", "PeopleSearchCoreResults.webpart", "PeopleRefinement.webpart", "PeopleSearchBox.dwp"
	};

	public override void FeatureActivated(SPFeatureReceiverProperties properties)
	{
		ULS.SendTraceTag(1372697u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "Activating search WebParts feature...");
		try
		{
			RemoveWebparts(properties);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(1372698u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Unexpected, "Activation failed: {0}", ex);
		}
	}

	public override void FeatureUpgrading(SPFeatureReceiverProperties properties, string upgradeActionName, IDictionary<string, string> parameters)
	{
		ULS.SendTraceTag(1372699u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "Upgrading search WebParts feature...");
		if (string.Equals(upgradeActionName, "RemoveOldWebparts", StringComparison.Ordinal))
		{
			try
			{
				RemoveWebparts(properties);
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(1372700u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Unexpected, "Upgrade failed: {0}", ex);
			}
		}
		if (string.Equals(upgradeActionName, "RemoveFiles", StringComparison.Ordinal))
		{
			try
			{
				RemoveFiles(properties, parameters["FileNames"]);
			}
			catch (Exception ex2)
			{
				ULS.SendTraceTag(1372701u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Unexpected, "Upgrade failed in RemoveFiles: {0}", ex2);
			}
		}
		if (string.Equals(upgradeActionName, "SyncTemplates", StringComparison.Ordinal))
		{
			try
			{
				SearchTemplatesUtility.ReprovisionDisplayTemplateFilesForFeature(properties, parameters, removeOnlyIfGhosted: true);
			}
			catch (Exception ex3)
			{
				ULS.SendTraceTag(1951888u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Unexpected, "Upgrade failed in {0}: {1}-{2}", "SyncTemplates", ex3.GetType(), ex3.StackTrace);
			}
		}
	}

	private static void RemoveWebparts(SPFeatureReceiverProperties properties)
	{
		RemoveWebparts(properties, OldWebparts);
	}

	internal static void RemoveWebparts(SPFeatureReceiverProperties properties, string[] webpartsToDelete)
	{
		ULS.SendTraceTag(1372702u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "Removing old webparts...");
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
		SPSite val = (SPSite)((parent is SPSite) ? parent : null);
		if (val == null)
		{
			return;
		}
		SPWeb rootWeb = val.RootWeb;
		if (rootWeb == null)
		{
			return;
		}
		SPList catalog = rootWeb.GetCatalog((SPListTemplateType)113);
		if (catalog == null)
		{
			return;
		}
		SPFolder rootFolder = catalog.RootFolder;
		if (rootFolder == null)
		{
			return;
		}
		foreach (string text in webpartsToDelete)
		{
			SPFile val2 = null;
			try
			{
				val2 = rootFolder.Files[text];
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(1372703u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "Webpart '{0}' not found in site '{1}': {2}", "<PII fileName>", "<PII galleryFolder.ParentWeb.Url>", ex.GetType());
			}
			if (val2 != null && val2.Exists)
			{
				try
				{
					val2.Delete();
					ULS.SendTraceTag(1372704u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "Webpart '{0}' removed from site '{1}", "<PII fileName>", "<PII galleryFolder.ParentWeb.Url>");
				}
				catch (Exception ex2)
				{
					ULS.SendTraceTag(1372705u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Unexpected, "Removing webpart '{0}' from site '{1}' failed: {2}-{3}", "<PII fileName>", "<PII galleryFolder.ParentWeb.Url>", ex2.GetType(), ex2.StackTrace);
				}
			}
		}
	}

	private static void RemoveFiles(SPFeatureReceiverProperties properties, string fileNamesParam)
	{
		ULS.SendTraceTag(1372706u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "Removing files...");
		if (properties == null || string.IsNullOrEmpty(fileNamesParam))
		{
			return;
		}
		string[] array = fileNamesParam.Trim().Split('|');
		SPFeature feature = properties.Feature;
		if (feature == null)
		{
			return;
		}
		object parent = feature.Parent;
		SPSite val = (SPSite)((parent is SPSite) ? parent : null);
		if (val == null)
		{
			return;
		}
		SPWeb rootWeb = val.RootWeb;
		if (rootWeb == null)
		{
			return;
		}
		string[] array2 = array;
		foreach (string text in array2)
		{
			string text2 = SPUtility.ConcatUrls(rootWeb.Url, text.Trim());
			SPFile val2 = null;
			try
			{
				ULS.SendTraceTag(1372707u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "Deleting file {0} from web {1}", "<PII fileUrl>", "<PII web.Url>");
				val2 = rootWeb.GetFile(text2);
			}
			catch
			{
				ULS.SendTraceTag(1372736u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "File {0} not found in site {1}", "<PII fileUrl>", "<PII web.Url>");
			}
			if (val2 != null && val2.Exists)
			{
				try
				{
					val2.Delete();
					ULS.SendTraceTag(1372737u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "File {0} removed from site {1}", "<PII fileUrl>", "<PII web.Url>");
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(1372738u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Unexpected, "Failed removing file {0} from site {1} exception: {2}-{3}", "<PII fileUrl>", "<PII web.Url>", ex.GetType(), ex.StackTrace);
				}
			}
		}
	}
}
