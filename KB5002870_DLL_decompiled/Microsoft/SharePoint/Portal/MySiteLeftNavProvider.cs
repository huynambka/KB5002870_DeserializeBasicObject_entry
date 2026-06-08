using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using Microsoft.SharePoint.Navigation;
using Microsoft.SharePoint.Portal.WebControls;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.Portal;

[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
public sealed class MySiteLeftNavProvider : SPNavigationProvider
{
	private static SPWeb CachedWeb
	{
		get
		{
			return GetContext<SPWeb>("MySiteLeftNavProvider_Web");
		}
		set
		{
			if (HttpContext.Current != null)
			{
				HttpContext.Current.Items["MySiteLeftNavProvider_Web"] = value;
			}
		}
	}

	protected override SPWeb Web
	{
		get
		{
			Initialize();
			return CachedWeb;
		}
	}

	private static T GetContext<T>(string key)
	{
		if (HttpContext.Current == null)
		{
			return default(T);
		}
		object obj = HttpContext.Current.Items[key];
		if (obj != null)
		{
			return (T)obj;
		}
		return default(T);
	}

	private void Initialize()
	{
		object obj = HttpContext.Current.Items["MySiteLeftNavProvider_Initialized"];
		if (obj == null)
		{
			HttpContext.Current.Items["MySiteLeftNavProvider_Initialized"] = true;
			Page page = HttpContext.Current.Handler as Page;
			CachedWeb = null;
			if (page is IPersonalPage { PersonalWeb: not null } personalPage && (page is MySitePublicWebPartPage || page is PersonalAdminPage || personalPage.PersonalWeb.ID == ((SPNavigationProvider)this).Web.ID))
			{
				CachedWeb = personalPage.PersonalWeb;
			}
			if (CachedWeb == null)
			{
				string text = "\r\n                        var menuDiv = document.getElementById('s4-leftpanel');\r\n                        if (menuDiv != null)\r\n                          menuDiv.style.display = 'none';\r\n                        ";
				SPPageContentManager.RegisterStartupScript(page, ((object)this).GetType(), "HideQLMenu", text);
			}
		}
	}
}
