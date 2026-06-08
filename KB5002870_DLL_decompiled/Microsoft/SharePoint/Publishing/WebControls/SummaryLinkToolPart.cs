using System;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls.WebParts;
using Microsoft.SharePoint.Publishing.Internal;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.WebPartPages;

namespace Microsoft.SharePoint.Publishing.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[CLSCompliant(false)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class SummaryLinkToolPart : ToolPart
{
	private string toolPartTitle = Resources.GetString("SummaryLinkWebpartToolpartTitle");

	private SummaryLinkWebPart summaryLinkWebPart;

	public SummaryLinkToolPart()
	{
		((Control)this).Init += Init_Hanlder;
	}

	private void Init_Hanlder(object sender, EventArgs e)
	{
		((Part)(object)this).Title = toolPartTitle;
		summaryLinkWebPart = ((ToolPart)this).ParentToolPane.SelectedWebPart as SummaryLinkWebPart;
		if (summaryLinkWebPart == null)
		{
			throw new SummaryLinkWebPartException(Resources.GetString("WrongWebpartTypeError"));
		}
	}

	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public override void ApplyChanges()
	{
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void CreateChildControls()
	{
		((Control)this).CreateChildControls();
	}
}
