using System;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.Portal.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
public class ReportLibrarySiteActionsMenuCustomizer : WebControl
{
	protected override void CreateChildControls()
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Expected O, but got Unknown
		SPWeb web = SPContext.Current.Web;
		if (web.Features[new Guid("0806D127-06E6-447a-980E-2E90B03101B8")] != null)
		{
			MenuItemTemplate val = new MenuItemTemplate();
			val.Text = StringResourceManager.GetString((LocStringId)7186);
			((Control)(object)val).ID = "CreateDashboard";
			val.ClientOnClickNavigateUrl = web.Url + "/_layouts/spnewdashboard.aspx";
			val.Description = StringResourceManager.GetString((LocStringId)7187);
			val.Sequence = 75;
			Controls.Add((Control)(object)val);
		}
	}

	protected override void OnLoad(EventArgs e)
	{
		EnsureChildControls();
		base.OnLoad(e);
	}
}
