using System;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using Microsoft.Office.Server.Internal.Resources;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.Portal.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[Obsolete("This control is no longer applicable and has been deprecated.")]
[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
public class MyPages : MyPagesCommon
{
	public MyPages()
	{
		base.Title = StringResourceManager.GetString("MyPage_MyPagesActionBar_Title_Text");
	}

	protected override void PreRenderControl(object sender, EventArgs e)
	{
		SPWeb val = null;
		if (Page is IPersonalPage)
		{
			val = ((IPersonalPage)Page).PersonalWeb;
			if (val == null)
			{
				bool canCreatePersonalSite = ((IPersonalPage)Page).MyProfile.CanCreatePersonalSite;
				Visible = canCreatePersonalSite;
				Controls.Add(new LiteralControl("<tr><td class=\"ms-vb\">" + SPHttpUtility.HtmlEncode(StringResourceManager.GetString((LocStringId)4430)) + "</td></tr>"));
				return;
			}
		}
		else
		{
			val = SPControl.GetContextWeb(HttpContext.Current);
		}
		LoadPages(val);
	}
}
