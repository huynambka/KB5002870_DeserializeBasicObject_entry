using System;
using System.ComponentModel;
using System.Globalization;
using System.Security.Permissions;
using System.Web;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class DistributionListsApprovalButton : ApprovalButton
{
	private string m_command = "Ribbon.ListForm.Display.Manage.DistributionListsApproval";

	[Category("Behavior")]
	[DefaultValue("")]
	public override string RibbonCommand => m_command;

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnLoad(EventArgs e)
	{
		base.OnLoad(e);
		if (Visible)
		{
			string keyOrValueToEncode = Convert.ToString(base.ItemId, CultureInfo.InvariantCulture);
			base.NavigateUrl = base.Web.GetServerRelativeUrlFromUrl("_admin/dmscmd.aspx?ID=") + SPHttpUtility.UrlKeyValueEncode(keyOrValueToEncode) + "&Cmd=Moderate&View=1";
		}
	}
}
