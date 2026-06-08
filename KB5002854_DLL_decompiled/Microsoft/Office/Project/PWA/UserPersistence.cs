using System;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Project.PWA;

[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class UserPersistence
{
	private Page _page;

	public UserPersistence(Page page)
	{
		if (!(page is IPJWebPage))
		{
			throw new Exception("PWA UserPersistence class can only be used on pages that implement IPJWebPage");
		}
		_page = page;
	}

	public void ProcessUserProperties()
	{
		if (!(_page.Request.HttpMethod == "POST") || !(HttpContext.Current.Request.Headers["persist_pwa_properties"] == "1"))
		{
			return;
		}
		foreach (string item in HttpContext.Current.Request.Form)
		{
			if (item.StartsWith("PWAUserProp_", StringComparison.Ordinal))
			{
				SetProperty(item, HttpUtility.UrlDecode(HttpContext.Current.Request.Form[item]));
			}
		}
	}

	public void SetProperty(string key, object sValue)
	{
		if (sValue == null)
		{
			sValue = string.Empty;
		}
		object propdata = null;
		string text = sValue as string;
		if (text == null)
		{
			if (!sValue.GetType().IsSerializable)
			{
				throw new ArgumentException("SetProperty must take an object that is Serializable.  Given data type is " + sValue.GetType().Name);
			}
			propdata = sValue;
		}
		PJContext.Current.PSI.PWAWebService.AdminSetUserProperty(key, text, propdata);
		((IPJWebPage)_page).OnPersistUserProperty(key, sValue);
	}

	public object GetProperty(string key)
	{
		return PJContext.Current.PSI.PWAWebService.AdminGetUserProperty(key);
	}
}
