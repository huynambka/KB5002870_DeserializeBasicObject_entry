using System;
using System.Collections.Generic;
using System.Globalization;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.Office.Server.Search.Administration;

internal static class SearchTemplatesUtility
{
	private const string HtmlDesignFeatureDisplayName = "HtmlDesign";

	internal const string FeatureReprovisionUpgradeActionName = "SyncTemplates";

	internal const string FeatureParameterNameFileNames = "FileNames";

	internal const char FileNameSeparator = '|';

	internal const string HtmlFileExtension = ".html";

	internal const string JsFileExtension = ".js";

	private static readonly Guid HtmlDesignFeatureId = new Guid("A4C654E4-A8DA-4db3-897C-A386048F7157");

	internal static void ReprovisionDisplayTemplateFilesForFeature(SPFeatureReceiverProperties properties, IDictionary<string, string> parameters, bool removeOnlyIfGhosted)
	{
		ULS.SendTraceTag(1951877u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "SearchTemplatesUtility.ReprovisionDisplayTemplateFilesForFeature - start");
		SPWeb rootWebFromFeatureProperties = GetRootWebFromFeatureProperties(properties);
		bool force = true;
		bool flag = rootWebFromFeatureProperties.Site.Features[HtmlDesignFeatureId] != null;
		if (flag)
		{
			PerformFeatureActivationAction(rootWebFromFeatureProperties, HtmlDesignFeatureId, deactivate: true, force, "HtmlDesign");
		}
		bool flag2 = parameters == null || !parameters.ContainsKey("FileNames") || string.IsNullOrEmpty(parameters["FileNames"]);
		string[] array = null;
		if (!flag2)
		{
			string text = parameters["FileNames"];
			array = text.Trim().Split('|');
			flag2 = array.Length == 1 && string.IsNullOrWhiteSpace(array[0]);
		}
		if (flag2)
		{
			ULS.SendTraceTag(1951878u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Unexpected, "SearchTemplatesUtility.ReprovisionDisplayTemplateFilesForFeature - no files specified in for web {0}", "<PII web.Url>");
		}
		else
		{
			ULS.SendTraceTag(1951879u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "SearchTemplatesUtility.ReprovisionDisplayTemplateFilesForFeature - start removing files on web {0}", "<PII web.Url>");
			RemoveFiles(rootWebFromFeatureProperties, array, removeOnlyIfGhosted);
			ULS.SendTraceTag(1951880u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "SearchTemplatesUtility.ReprovisionDisplayTemplateFilesForFeature - end removing files on web {0}", "<PII web.Url>");
		}
		Guid definitionId = properties.Feature.DefinitionId;
		string featureDisplayName = (((SPPersistedObject)(object)properties.Feature.Definition != (SPPersistedObject)null) ? ((SPPersistedObject)properties.Feature.Definition).DisplayName : "");
		PerformFeatureActivationAction(rootWebFromFeatureProperties, definitionId, deactivate: true, force, featureDisplayName);
		PerformFeatureActivationAction(rootWebFromFeatureProperties, definitionId, deactivate: false, force, featureDisplayName);
		if (flag)
		{
			PerformFeatureActivationAction(rootWebFromFeatureProperties, HtmlDesignFeatureId, deactivate: false, force, "HtmlDesign");
		}
		ULS.SendTraceTag(1951881u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "SearchTemplatesUtility.ReprovisionDisplayTemplateFilesForFeature - end");
	}

	private static void PerformFeatureActivationAction(SPWeb web, Guid featureId, bool deactivate, bool force, string featureDisplayName)
	{
		if (deactivate)
		{
			web.Site.Features.Remove(featureId, force);
		}
		else
		{
			web.Site.Features.Add(featureId, force);
		}
		string text = (deactivate ? "de-activated" : "re-activated");
		ULS.SendTraceTag(1951882u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "SearchTemplatesUtility.ReprovisionDisplayTemplateFilesForFeature - {0}{1} feature {2} {3} on web {4}", force ? "force " : "", text, featureId, "<PII featureDisplayNameToLog>", "<PII web.Url>");
	}

	internal static SPSite GetSiteFromFeatureProperties(SPFeatureReceiverProperties properties)
	{
		if (properties == null)
		{
			throw new ArgumentNullException("properties");
		}
		if (properties.Feature == null)
		{
			throw new ArgumentNullException("properties.Feature");
		}
		object parent = properties.Feature.Parent;
		SPSite val = (SPSite)((parent is SPSite) ? parent : null);
		if (val == null)
		{
			throw new ArgumentNullException("properties.Feature.Parent");
		}
		return val;
	}

	internal static SPWeb GetRootWebFromFeatureProperties(SPFeatureReceiverProperties properties)
	{
		SPSite siteFromFeatureProperties = GetSiteFromFeatureProperties(properties);
		return siteFromFeatureProperties.RootWeb;
	}

	internal static void RemoveFiles(SPWeb web, IEnumerable<string> webRelativeFileNamesWithoutExtension, bool removeOnlyIfGhosted)
	{
		foreach (string item in webRelativeFileNamesWithoutExtension)
		{
			RemoveFileFromWeb(web, item, ".html", removeOnlyIfGhosted);
			RemoveFileFromWeb(web, item, ".js", removeOnlyIfGhosted);
		}
	}

	private static void RemoveFileFromWeb(SPWeb web, string webRelativeFilePath, string fileExtension, bool removeOnlyIfGhosted)
	{
		//IL_00cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d2: Invalid comparison between Unknown and I4
		string text = SPUtility.ConcatUrls(web.Url, string.Format(CultureInfo.InvariantCulture, "{0}{1}", new object[2]
		{
			webRelativeFilePath.Trim(),
			fileExtension
		}));
		SPFile val = null;
		try
		{
			ULS.SendTraceTag(1951883u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "SearchTemplatesUtility.RemoveFileFromWeb - Retrieving file {0} on web {1}", "<PII fileUrl>", "<PII web.Url>");
			val = web.GetFile(text);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(1951884u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "SearchTemplatesUtility.RemoveFileFromWeb - File {0} not found on web {1} due to {2}", "<PII fileUrl>", "<PII web.Url>", ex.GetType());
		}
		if (val == null || !val.Exists)
		{
			return;
		}
		if (!removeOnlyIfGhosted || (removeOnlyIfGhosted && (int)val.CustomizedPageStatus != 2))
		{
			try
			{
				val.Delete();
				ULS.SendTraceTag(1951885u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "SearchTemplatesUtility.RemoveFileFromWeb - File {0} removed from web {1}", "<PII fileUrl>", "<PII web.Url>");
				return;
			}
			catch (Exception ex2)
			{
				ULS.SendTraceTag(1951886u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Unexpected, "SearchTemplatesUtility.RemoveFileFromWeb - Failed removing file {0} from web {1} exception: {2}-{3}", "<PII fileUrl>", "<PII web.Url>", ex2.GetType(), ex2.StackTrace);
				return;
			}
		}
		if (removeOnlyIfGhosted)
		{
			ULS.SendTraceTag(1951887u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "SearchTemplatesUtility.RemoveFileFromWeb - File {0} not removed from web {1} because it is unghosted", "<PII fileUrl>", "<PII web.Url>");
		}
	}
}
