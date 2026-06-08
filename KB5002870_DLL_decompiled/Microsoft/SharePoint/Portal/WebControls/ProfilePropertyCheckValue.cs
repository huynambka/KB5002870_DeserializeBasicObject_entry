using System;
using System.ComponentModel;
using System.Security.Permissions;
using System.Web;
using System.Web.UI.WebControls;
using Microsoft.Office.Server.UserProfiles;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.Portal.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[DefaultProperty("Text")]
[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
public class ProfilePropertyCheckValue : Label, IDesignTimeHtmlProvider
{
	private string m_strPropertyNames;

	public string PropertyNames
	{
		get
		{
			return m_strPropertyNames;
		}
		set
		{
			m_strPropertyNames = value;
		}
	}

	string IDesignTimeHtmlProvider.GetDesignTimeHtml()
	{
		string text = ((PropertyNames == null) ? string.Empty : PropertyNames);
		return SPHttpUtility.HtmlEncode(text);
	}

	protected override void OnPreRender(EventArgs e)
	{
		base.OnPreRender(e);
		ProfilePropertyLoader profilePropertyLoader = ProfilePropertyLoader.FindLoader(Page);
		UserProfile userProfile = ProfileLoader.GetProfileLoader().GetUserProfile();
		if (profilePropertyLoader != null && profilePropertyLoader.IsError)
		{
			return;
		}
		try
		{
			string[] array = m_strPropertyNames.Split(',');
			string[] array2 = array;
			foreach (string text in array2)
			{
				ProfileValueCollectionBase profileValueCollectionBase = null;
				profileValueCollectionBase = ((profilePropertyLoader == null) ? userProfile[text] : profilePropertyLoader.GetProfileValueCollection(text));
				if (profileValueCollectionBase == null || profileValueCollectionBase.Count == 0)
				{
					Visible = false;
					Text = string.Empty;
					break;
				}
			}
		}
		catch (PropertyIsPrivateException)
		{
			Text = SPHttpUtility.HtmlEncode(StringResourceManager.GetString((LocStringId)2033));
		}
		catch
		{
			Text = string.Empty;
		}
	}
}
