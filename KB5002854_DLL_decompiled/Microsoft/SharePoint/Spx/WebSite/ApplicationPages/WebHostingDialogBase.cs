using System;
using System.Globalization;
using System.Web;
using System.Web.UI;
using Microsoft.Security.Application;
using Microsoft.SharePoint.Spx.WebsiteCore;

namespace Microsoft.SharePoint.Spx.WebSite.ApplicationPages;

public class WebHostingDialogBase : SharepointLayoutsPageBase
{
	private int cultureId = -1;

	private string cultureName;

	private CultureInfo cultureInfo;

	protected CultureInfo DialogCultureInfo
	{
		get
		{
			if (cultureInfo == null)
			{
				cultureInfo = CultureInfo.GetCultureInfo(GetCultureName());
			}
			return cultureInfo;
		}
	}

	protected virtual string ResourcePrefix => null;

	protected override SPBasePermissions RightsRequired => (SPBasePermissions)262144;

	protected override void OnPreRender(EventArgs e)
	{
		((Control)this).OnPreRender(e);
		((Page)this).Response.CacheControl = "no-cache";
		((Page)this).Response.AddHeader("Pragma", "no-cache");
		((Page)this).Response.Expires = -1;
	}

	protected string GetCultureName()
	{
		if (cultureName == null)
		{
			SPWeb web = SPContext.Current.Web;
			cultureName = web.Locale.Name;
		}
		return cultureName;
	}

	protected int GetCultureId()
	{
		if (cultureId == -1)
		{
			CultureInfo dialogCultureInfo = DialogCultureInfo;
			if (dialogCultureInfo != null)
			{
				cultureId = dialogCultureInfo.LCID;
			}
		}
		return cultureId;
	}

	protected string GetStringRaw(string resourceKey)
	{
		if (ResourcePrefix != null)
		{
			resourceKey = ResourcePrefix + "." + resourceKey;
		}
		return Loc.Get(resourceKey);
	}

	protected virtual string GetString(string resourceKey)
	{
		return HttpUtility.HtmlEncode(GetStringRaw(resourceKey));
	}

	protected string GetStringJS(string resourceKey)
	{
		return AntiXss.JavaScriptEncode(GetStringRaw(resourceKey), false);
	}
}
