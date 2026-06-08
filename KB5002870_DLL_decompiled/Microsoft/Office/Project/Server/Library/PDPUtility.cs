using System;
using System.Globalization;
using Microsoft.Office.Project.Server.Diagnostics;
using Microsoft.SharePoint;

namespace Microsoft.Office.Project.Server.Library;

internal static class PDPUtility
{
	public static SPList GetPDPListObject(SPSite site)
	{
		if (site == null)
		{
			throw new ArgumentNullException("site", "SPSite cannot be null");
		}
		SPList pdpList = null;
		SPSiteUtility.DoActionForPwaWeb(site, delegate(SPWeb web)
		{
			pdpList = GetPDPListObject(web);
		});
		return pdpList;
	}

	public static SPList GetPDPListObject(SPWeb pwaWeb)
	{
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Expected O, but got Unknown
		if (pwaWeb == null)
		{
			throw new ArgumentNullException("pwaWeb", "Parameter pwaWeb cannot be null");
		}
		foreach (SPList item in (SPBaseCollection)pwaWeb.Lists)
		{
			SPList val = item;
			if (val.TemplateFeatureId.Equals(ProjectDetailPages.PROJECT_DETAIL_PAGES_FEATURE_UID) && val.RootFolder.Url.Equals("Project Detail Pages", StringComparison.OrdinalIgnoreCase))
			{
				return val;
			}
		}
		ULS.SendTraceTag(6150029u, ULSCat.msoulscat_PS_ProjectWebAccess, ULSTraceLevel.Monitorable, "GetPDPListObject Could not access Project Detail Pages library.");
		return null;
	}

	public static int GetPDPPageType(SPListItem item)
	{
		if (item == null)
		{
			return 0;
		}
		string text = Convert.ToString(((SPItem)item)["PageType"], CultureInfo.InvariantCulture);
		string[] array = text.Split('(', ')');
		try
		{
			return int.Parse(array[1], CultureInfo.InvariantCulture.NumberFormat);
		}
		catch (IndexOutOfRangeException)
		{
		}
		catch (FormatException)
		{
		}
		catch (OverflowException)
		{
		}
		return 0;
	}

	public static bool TryGetItemByUniqueId(this SPList pdpList, Guid pdpUid, out SPListItem item)
	{
		try
		{
			item = pdpList.GetItemByUniqueId(pdpUid);
			return true;
		}
		catch (ArgumentException)
		{
			ULS.SendTraceTag(7209361u, ULSCat.msoulscat_PS_ProjectServerGeneral, ULSTraceLevel.High, "Failed to find pdp in SharePoint PDP Item List. PDP: {0}", pdpUid);
			item = null;
			return false;
		}
	}
}
