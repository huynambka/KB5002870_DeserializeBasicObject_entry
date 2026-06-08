using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Security.Permissions;
using System.Text;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Applications.HierarchyTasksList;

[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
internal sealed class SPHierarchyTaskListWebEventReceiver : SPWebEventReceiver
{
	private const string MPP_URL_LIST_PROP_KEY = "MppUrl";

	public override void WebProvisioned(SPWebEventProperties properties)
	{
		base.WebProvisioned(properties);
		IEnumerable<SPList> enumerable = from l in properties.Web.Lists.OfType<SPList>()
			where l.BaseTemplate == SPListTemplateType.TasksWithTimelineAndHierarchy
			select l;
		foreach (SPList item in enumerable)
		{
			UpdateOldProperties(properties.Web, item);
		}
	}

	private static string ComputeNewMppName(SPWeb web, SPList list)
	{
		string text = KeepLettersDigitsAndSpaces(web.Title);
		string text2 = KeepLettersDigitsAndSpaces(list.Title);
		return string.Format(CultureInfo.InvariantCulture, "{0}-{1}.mpp", new object[2] { text, text2 });
	}

	private static string ComputeWebRelativeFileUrl(string mppName)
	{
		return "SiteAssets/" + StripQueryStringFromMppUrl(mppName);
	}

	private static SPFile GetFile(SPWeb web, string webRelativeUrl)
	{
		try
		{
			return web.GetFile(webRelativeUrl);
		}
		catch (FileNotFoundException)
		{
			return null;
		}
	}

	private static string KeepLettersDigitsAndSpaces(string title)
	{
		StringBuilder stringBuilder = new StringBuilder(title);
		int i = 0;
		for (int length = stringBuilder.Length; i < length; i++)
		{
			char c = stringBuilder[i];
			if (!char.IsLetterOrDigit(c) && c != ' ')
			{
				stringBuilder[i] = '_';
			}
		}
		return stringBuilder.ToString();
	}

	private static string StripQueryStringFromMppUrl(string mppName)
	{
		int num = mppName.IndexOf('?');
		if (num > 0)
		{
			return mppName.Substring(0, num);
		}
		return mppName;
	}

	private static void UpdateOldProperties(SPWeb web, SPList list)
	{
		string text = list.Properties["MppUrl"] as string;
		if (!string.IsNullOrEmpty(text))
		{
			ULS.SendTraceTag(2471882u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "Found mpp '{0}' for the list '{1}'", text, list.ID);
			string text2 = ComputeWebRelativeFileUrl(text);
			SPFile file = GetFile(web, text2);
			if (file != null && file.Exists)
			{
				string text3 = ComputeNewMppName(web, list);
				string text4 = ComputeWebRelativeFileUrl(text3);
				SPFile file2 = GetFile(web, text4);
				if (file2 == null || !file2.Exists)
				{
					ULS.SendTraceTag(2491226u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "Moving \"{0}\" to \"{1}\"", text2, text4);
					file.MoveTo(text4);
					list.Properties["MppUrl"] = text3;
					list.Update();
				}
				else
				{
					ULS.SendTraceTag(2491227u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "There's already a file at \"{0}\" so not updating the list", text4);
				}
			}
			else
			{
				ULS.SendTraceTag(2491228u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "List points to an mpp that doesn't exist; removing the {0} property", "MppUrl");
				list.Properties.Remove("MppUrl");
				list.Update();
				SPHierarchyTaskListEventReceiver.CleanupNewHierarchyList(list);
			}
		}
		else
		{
			ULS.SendTraceTag(2471886u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "No {0} on the list {1}", "MppUrl", list.ID);
		}
	}
}
