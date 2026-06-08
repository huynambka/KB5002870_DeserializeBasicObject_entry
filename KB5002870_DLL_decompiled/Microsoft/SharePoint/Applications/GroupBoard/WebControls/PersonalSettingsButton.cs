using System;
using System.ComponentModel;
using System.Globalization;
using System.Security.Permissions;
using System.Web;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.Applications.GroupBoard.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[EditorBrowsable(EditorBrowsableState.Never)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class PersonalSettingsButton : FormButton
{
	public override bool Visible
	{
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		get
		{
			if (SPRequestParameterUtility.QueryStringEquals(Context.Request, "PersonalSetting", "1", StringComparison.OrdinalIgnoreCase) || (base.Web != null && !base.Web.DoesUserHavePermissions(SPBasePermissions.BrowseUserInfo)))
			{
				return false;
			}
			return base.Visible;
		}
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		set
		{
			base.Visible = value;
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnLoad(EventArgs e)
	{
		base.OnLoad(e);
		if (Visible)
		{
			if (string.IsNullOrEmpty(base.Text))
			{
				base.Text = SPHttpUtility.NoEncode(SPResource.GetString("WAToolbarButtonPersonalSettings"));
			}
			if (string.IsNullOrEmpty(base.ImageUrl))
			{
				base.ImageUrl = "/" + SPUtility.ContextLayoutsFolder + "/images/gbwapset.gif";
			}
			if (string.IsNullOrEmpty(base.OnClientClick) && base.List != null)
			{
				base.NavigateUrl = base.Web.Url + "/" + base.List.Forms[PAGETYPE.PAGE_EDITFORM].Url + "?ID=" + Convert.ToString(base.ItemId, CultureInfo.InvariantCulture) + "&PersonalSetting=1";
			}
		}
	}
}
