using System;
using System.Web;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Publishing.Internal;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.Publishing.WebControls;

internal static class ConsoleVisibleUtilities
{
	internal const string ConsoleOn = "true";

	internal const string ConsoleOff = "false";

	internal const string PreviewModeOn = "true";

	internal const string PreviewModeName = "PagePreview";

	internal const string CookieNamePrefix = "ConsoleVisible";

	internal const string DefaultVisiblity = "DefaultConsoleVisibility";

	internal static string CookieName => "ConsoleVisible" + ConsoleUtilities.ContextualSite.ID.ToString();

	internal static bool InPreviewMode => HttpContext.Current.Request.QueryString.Get("PagePreview") == "true";

	internal static bool ForceShowStatusBar
	{
		get
		{
			if (ConsoleUtilities.ContextualListItemCached is ICachedPage cp)
			{
				return ConsoleUtilities.IsNewVariationSourceAvailable(cp);
			}
			return false;
		}
	}

	public static bool CanShowSiteActionsMenuItems
	{
		get
		{
			//IL_0009: Unknown result type (might be due to invalid IL or missing references)
			//IL_0010: Unknown result type (might be due to invalid IL or missing references)
			//IL_0012: Unknown result type (might be due to invalid IL or missing references)
			//IL_0017: Unknown result type (might be due to invalid IL or missing references)
			//IL_0018: Unknown result type (might be due to invalid IL or missing references)
			//IL_001b: Unknown result type (might be due to invalid IL or missing references)
			//IL_001d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0022: Unknown result type (might be due to invalid IL or missing references)
			//IL_0023: Unknown result type (might be due to invalid IL or missing references)
			//IL_0026: Unknown result type (might be due to invalid IL or missing references)
			//IL_0028: Unknown result type (might be due to invalid IL or missing references)
			//IL_002d: Unknown result type (might be due to invalid IL or missing references)
			//IL_002e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			//IL_0033: Unknown result type (might be due to invalid IL or missing references)
			//IL_0038: Unknown result type (might be due to invalid IL or missing references)
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			SPBasePermissions val = (SPBasePermissions)756052856929L;
			CombinedBasePermissions combinedBasePermissions = new CombinedBasePermissions();
			if ((SPBasePermissions)(val | combinedBasePermissions.ListItemPermissions) == val && (SPBasePermissions)(val | combinedBasePermissions.ListPermissions) == val && (SPBasePermissions)(val | combinedBasePermissions.RootSitePermissions) == val)
			{
				return (SPBasePermissions)(val | combinedBasePermissions.SitePermissions) != val;
			}
			return true;
		}
	}

	public static bool CurrentCachedPageIsPublishedVersion()
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Invalid comparison between Unknown and I4
		ICachedListItem contextualListItemCached = ConsoleUtilities.ContextualListItemCached;
		if (contextualListItemCached == null)
		{
			return false;
		}
		return (int)contextualListItemCached.Level == 1;
	}

	public static bool CanConsoleCurrentlyBeVisible()
	{
		bool inPreviewMode = InPreviewMode;
		SPWeb contextualWeb = ConsoleUtilities.ContextualWeb;
		SPList contextualList = ConsoleUtilities.ContextualList;
		if (contextualWeb == null)
		{
			string output = "Context SPWeb is null!  Hiding Console.";
			ULS.SendTraceTag(913274160u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Medium, output);
			return false;
		}
		bool flag = false;
		if (contextualList != null)
		{
			flag = ((SPSecurableObject)contextualList).DoesUserHavePermissions((SPBasePermissions)4);
		}
		if (((SPSecurableObject)contextualWeb).DoesUserHavePermissions((SPBasePermissions)4) || flag)
		{
			return !inPreviewMode;
		}
		return false;
	}

	public static void ToggleConsoleOn()
	{
		HttpContext current = HttpContext.Current;
		current.Response.Cookies.Add(new HttpCookie(CookieName, "true"));
		current.Response.Cookies[CookieName].Expires = DateTime.Now.AddYears(1);
		current.Items[CookieName] = "true";
	}

	public static void ToggleConsoleOff()
	{
		HttpContext current = HttpContext.Current;
		current.Response.Cookies.Add(new HttpCookie(CookieName, "false"));
		current.Response.Cookies[CookieName].Expires = DateTime.Now.AddYears(1);
		current.Items[CookieName] = "false";
	}

	internal static bool ConsoleAppliesInCurrentContext()
	{
		if (!ConsoleUtilities.IsDocLibListItem() && !ConsoleUtilities.IsNewListItem())
		{
			return false;
		}
		if (ConsoleUtilities.IsMasterPageGalleryUrlForSite())
		{
			return false;
		}
		SPContext current = SPContext.Current;
		if (current == null || current.Web.Features[FeatureIds.Publishing] == null)
		{
			return false;
		}
		return true;
	}

	public static bool GetConsoleFullyVisible()
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Invalid comparison between Unknown and I4
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Invalid comparison between Unknown and I4
		if (!ConsoleAppliesInCurrentContext())
		{
			return false;
		}
		SPControlMode formContextMode = ConsoleUtilities.FormContextMode;
		if ((int)formContextMode == 2)
		{
			return true;
		}
		if ((int)SPContext.Current.FileLevel != 1)
		{
			return true;
		}
		HttpContext current = HttpContext.Current;
		if (current.Items[CookieName] != null)
		{
			return current.Items[CookieName].ToString() == "true";
		}
		return GetConsoleVisibleCookieValue();
	}

	public static bool GetConsoleVisibleCookieValue()
	{
		return GetConsoleVisibleCookieValue(ConsoleUtilities.ContextualSite.ID);
	}

	public static bool GetConsoleVisibleCookieValue(Guid siteId)
	{
		HttpContext current = HttpContext.Current;
		bool result = false;
		if (current.Items["DefaultConsoleVisibility"] != null)
		{
			result = current.Items["DefaultConsoleVisibility"].ToString() == "true";
		}
		HttpCookie httpCookie = current.Request.Cookies["ConsoleVisible" + siteId.ToString()];
		if (httpCookie != null)
		{
			if (httpCookie.Value == "true")
			{
				result = CanShowSiteActionsMenuItems;
			}
			else if (httpCookie.Value == "false")
			{
				result = false;
			}
		}
		return result;
	}

	internal static bool IsRibbonAlwaysShownByDefault(SPWeb web)
	{
		bool result = true;
		if (web != null)
		{
			ICacheManager managerForContextSite = CacheManagerFactory.GetManagerForContextSite();
			ICachedArea cachedArea = managerForContextSite.ObjectFactory.CreateWebFromUrl(web.ServerRelativeUrl);
			if (cachedArea != null)
			{
				result = !CommonUtilities.GetBooleanProperty(cachedArea.Properties, "__DisplayShowHideRibbonActionId", defaultValue: true);
			}
		}
		return result;
	}
}
