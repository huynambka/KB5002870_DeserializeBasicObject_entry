using System;
using System.ComponentModel;
using System.Drawing.Design;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.Office.Server.UserProfiles;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.Portal.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class MySiteLogoImage : ImageRegistration
{
	private string m_strLogoImageUrl = "";

	[Editor("System.Web.UI.Design.ImageUrlEditor, System.Web.UI.Design.dll", typeof(UITypeEditor))]
	public string LogoImageUrl
	{
		get
		{
			return m_strLogoImageUrl;
		}
		set
		{
			m_strLogoImageUrl = value;
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnLoad(EventArgs e)
	{
		if (SPContext.Current.IsPopUI)
		{
			((WebControl)(object)this).Enabled = false;
			return;
		}
		((Control)this).OnLoad(e);
		Initialize();
		((Control)(object)this).EnableViewState = false;
	}

	private void Initialize()
	{
		if (!((WebControl)(object)this).Enabled)
		{
			return;
		}
		SPWeb val = null;
		bool flag = false;
		bool flag2 = false;
		((WebControl)(object)this).Height = Unit.Pixel(60);
		((WebControl)(object)this).Width = Unit.Pixel(60);
		UserProfile ownerProfile = IdentityControl.GetOwnerProfile(HttpContext.Current.Handler as Page, SPControl.GetContextWeb(HttpContext.Current));
		if (ownerProfile != null)
		{
			((Image)(object)this).ImageUrl = UserProfileGlobal.GetMediumThumbnailUrl((string)ownerProfile["PictureURL"].Value);
			flag = !string.IsNullOrEmpty(((Image)(object)this).ImageUrl);
			((Image)(object)this).AlternateText = (string)ownerProfile["PreferredName"].Value;
			flag2 = !string.IsNullOrEmpty(((Image)(object)this).AlternateText);
			if (!flag || !flag2)
			{
				val = ((((Control)(object)this).Context == null) ? SPControl.GetContextWeb(HttpContext.Current) : SPControl.GetContextWeb(((Control)(object)this).Context));
				if (val != null)
				{
					if (!flag)
					{
						((Image)(object)this).ImageUrl = val.SiteLogoUrl;
						flag = !string.IsNullOrEmpty(((Image)(object)this).ImageUrl);
					}
					if (!flag2)
					{
						((Image)(object)this).AlternateText = val.SiteLogoDescription;
						flag2 = !string.IsNullOrEmpty(((Image)(object)this).AlternateText);
					}
				}
			}
		}
		if (!flag)
		{
			((Image)(object)this).ImageUrl = LogoImageUrl;
			if (string.IsNullOrEmpty(((Image)(object)this).ImageUrl))
			{
				((Image)(object)this).ImageUrl = "/" + SPUtility.ContextLayoutsFolder + "/images/blank.gif";
			}
		}
		if (!flag2)
		{
			((Image)(object)this).AlternateText = "";
			((Image)(object)this).GenerateEmptyAlternateText = true;
		}
	}

	protected override void OnPreRender(EventArgs e)
	{
		if (((WebControl)(object)this).Enabled)
		{
			if (string.IsNullOrEmpty(((Image)(object)this).ImageUrl))
			{
				Initialize();
			}
			MdsChromeControl.RegisterPageUpdateJson("{\r\n                    \"ImageUrl\" : \"" + ((Image)(object)this).ImageUrl + "\", \r\n                    \"AlternateText\" : \"" + ((Image)(object)this).AlternateText + "\" \r\n                }", (Control)(object)this);
			MdsChromeControl.RegisterPageUpdateFunction("SiteLogoImagePageUpdate(ctrl, data);", (Control)(object)this);
			((ImageRegistration)this).OnPreRender(e);
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void Render(HtmlTextWriter output)
	{
		if (((WebControl)(object)this).Enabled)
		{
			if (string.IsNullOrEmpty(((Image)(object)this).ImageUrl))
			{
				Initialize();
			}
			((WebControl)this).Render(output);
		}
	}
}
