using System;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Portal.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[Obsolete("This control is no longer applicable and has been deprecated.")]
[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
public class SharedLists : MyListsCommon
{
	public SharedLists()
	{
		base.Title = StringResourceManager.GetString((LocStringId)4471);
	}

	protected override void PreRenderControl(object sender, EventArgs e)
	{
		SPWeb val = null;
		IPersonalPage personalPage = Page as IPersonalPage;
		if (personalPage != null)
		{
			if (personalPage.IsProfileError)
			{
				Visible = false;
				return;
			}
			val = personalPage.PersonalWeb;
		}
		else if (!DesignTimeHtmlProviderHelper.IsRenderingDesignTime)
		{
			Controls.Add(new LiteralControl("<tr><td class=\"ms-vb\">" + SPHttpUtility.HtmlEncode(StringResourceManager.GetString((LocStringId)4429)) + "</td></tr>"));
			return;
		}
		if (val != null)
		{
			LoadListsFromWeb(val);
		}
		else
		{
			bool canCreatePersonalSite = personalPage.MyProfile.CanCreatePersonalSite;
			Visible = canCreatePersonalSite;
		}
		LoadListsForRender();
	}
}
