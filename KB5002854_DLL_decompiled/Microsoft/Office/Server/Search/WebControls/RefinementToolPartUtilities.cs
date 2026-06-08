using System;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Publishing.Navigation;

namespace Microsoft.Office.Server.Search.WebControls;

public class RefinementToolPartUtilities
{
	internal static bool IsManagedNavigationEnabledOnSPWeb()
	{
		if (IsGlobalNavigationManagedNavigation(SPContext.Current.Web))
		{
			return true;
		}
		return IsCurrentNavigationManagedNavigation(SPContext.Current.Web);
	}

	internal static Guid GetTermStoreId()
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Expected O, but got Unknown
		WebNavigationSettings val = new WebNavigationSettings(SPContext.Current.Web);
		return val.GlobalNavigation.TermStoreId;
	}

	internal static Guid GetTermSetId()
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Expected O, but got Unknown
		WebNavigationSettings val = new WebNavigationSettings(SPContext.Current.Web);
		return val.GlobalNavigation.TermSetId;
	}

	private static bool IsCurrentNavigationManagedNavigation(SPWeb web)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected O, but got Unknown
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Expected I4, but got Unknown
		WebNavigationSettings val = new WebNavigationSettings(web);
		if (val.LoadError != null)
		{
			ULS.SendTraceTag(2135065u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Verbose, "TaxonomyRefinementScritWebPart - Failed to load navigaiontion setting for web, assuming managed navigation is not used for current navigation. {0}", val.LoadError.GetType());
			return false;
		}
		StandardNavigationSource source = val.CurrentNavigation.Source;
		switch (source - 2)
		{
		case 1:
			if (web.ParentWeb == null)
			{
				return false;
			}
			return IsCurrentNavigationManagedNavigation(web.ParentWeb);
		case 0:
			return true;
		default:
			return false;
		}
	}

	private static bool IsGlobalNavigationManagedNavigation(SPWeb web)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected O, but got Unknown
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Expected I4, but got Unknown
		WebNavigationSettings val = new WebNavigationSettings(web);
		if (val.LoadError != null)
		{
			ULS.SendTraceTag(2135066u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Verbose, "TaxonomyRefinementScritWebPart - Failed to load navigaiontion setting for web, assuming managed navigation is not used for global navigation. {0}", val.LoadError.GetType());
			return false;
		}
		StandardNavigationSource source = val.GlobalNavigation.Source;
		switch (source - 2)
		{
		case 1:
			if (web.ParentWeb == null)
			{
				return false;
			}
			return IsGlobalNavigationManagedNavigation(web.ParentWeb);
		case 0:
			return true;
		default:
			return false;
		}
	}
}
