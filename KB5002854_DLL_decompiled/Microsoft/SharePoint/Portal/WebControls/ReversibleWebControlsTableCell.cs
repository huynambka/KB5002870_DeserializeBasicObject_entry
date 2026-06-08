using System;
using System.Security.Permissions;
using System.Web;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Portal.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[Obsolete("This control is obsolete.")]
[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
public class ReversibleWebControlsTableCell : TableCell
{
	public bool ReverseAlignIfRTL;

	protected override void OnPreRender(EventArgs ea)
	{
		if (ReverseAlignIfRTL)
		{
			string text = base.Attributes["align"];
			if (text != null)
			{
				base.Attributes["align"] = SiteInfo.ReverseAlignValueIfRTL(text);
			}
		}
		base.OnPreRender(ea);
	}
}
