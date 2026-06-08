using System;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.Office.Server.UserProfiles;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Portal.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
public class MySiteDataSource : SiteMapDataSource, IPostBackEventHandler
{
	private static MySiteDataSource m_ds;

	public void RaisePostBackEvent(string eventArgs)
	{
		UserProfile userProfile = MySiteUserControlHelpers.GetUserProfile();
		if (eventArgs != null)
		{
			if (eventArgs.Equals("Pin", StringComparison.OrdinalIgnoreCase))
			{
				SPWeb val = SiteInfo.CurrentWeb();
				AddPinnedLink(userProfile, val.Title, SPAlternateUrl.ContextUri);
			}
			else
			{
				DeletePinnedLink(userProfile, eventArgs);
			}
		}
		OnDataSourceChanged(new EventArgs());
	}

	internal static void AddPinnedLink(UserProfile profile, string title, Uri url)
	{
		profile.PersonalizationLinks.Create(title, url);
	}

	internal static void DeletePinnedLink(UserProfile profile, string url)
	{
		PersonalizationLink[] items = profile.PersonalizationLinks.GetItems();
		PersonalizationLink personalizationLink = null;
		PersonalizationLink[] array = items;
		foreach (PersonalizationLink personalizationLink2 in array)
		{
			if (url.StartsWith(SPEncode.UrlDecodeAsUrl(personalizationLink2.Url), StringComparison.OrdinalIgnoreCase))
			{
				personalizationLink = personalizationLink2;
				break;
			}
		}
		personalizationLink?.Delete();
	}

	internal static string GetUnpinCallback(string txt)
	{
		try
		{
			return m_ds.Page.ClientScript.GetPostBackEventReference(m_ds, txt);
		}
		catch (NullReferenceException)
		{
			return string.Empty;
		}
	}

	internal static string GetPinCallback()
	{
		try
		{
			return m_ds.Page.ClientScript.GetPostBackEventReference(m_ds, "Pin");
		}
		catch (NullReferenceException)
		{
			return string.Empty;
		}
	}

	protected override void OnLoad(EventArgs e)
	{
		m_ds = this;
		base.OnPreRender(e);
	}
}
