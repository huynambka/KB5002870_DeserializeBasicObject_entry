using System;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.Office.Server.Search.WebControls;
using Microsoft.Office.Server.UserProfiles;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.Portal.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
public sealed class MySiteSearchBoxDefaultOverride : SPControl
{
	private int m_DefaultId = 1001;

	public int DefaultId
	{
		get
		{
			return m_DefaultId;
		}
		set
		{
			m_DefaultId = value;
		}
	}

	private SearchBoxScriptWebPart int_FindSearchBoxWebPart(string contentPlaceHolderName)
	{
		SearchBoxScriptWebPart val = null;
		if (((Control)(object)this).Page.Master.FindControl(contentPlaceHolderName) is ContentPlaceHolder contentPlaceHolder)
		{
			Control control = contentPlaceHolder.FindControl("searchInputBox");
			val = (SearchBoxScriptWebPart)(object)((control is SearchBoxScriptWebPart) ? control : null);
			if (val == null)
			{
				Control control2 = contentPlaceHolder.FindControl("SmallInputSearchBox1");
				val = (SearchBoxScriptWebPart)(object)((control2 is SearchBoxScriptWebPart) ? control2 : null);
			}
		}
		return val;
	}

	protected override void OnLoad(EventArgs e)
	{
		((Control)this).OnLoad(e);
		SearchBoxScriptWebPart val = int_FindSearchBoxWebPart("PlaceHolderMain");
		if (val == null)
		{
			val = int_FindSearchBoxWebPart("PlaceHolderSearchArea");
		}
		if (val != null)
		{
			val.DefaultDropdownNodeId = DefaultId;
			UserProfile userProfile = MySiteUserControlHelpers.GetUserProfile();
			if (userProfile != null && userProfile.PersonalSiteCapabilities.HasFlag(PersonalSiteCapabilities.Guest))
			{
				((Control)(object)val).Visible = false;
			}
		}
	}
}
