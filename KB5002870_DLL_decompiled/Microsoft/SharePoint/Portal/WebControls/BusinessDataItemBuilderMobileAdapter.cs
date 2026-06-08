using System;
using System.Security.Permissions;
using System.Web;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.WebPartPages;

namespace Microsoft.SharePoint.Portal.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class BusinessDataItemBuilderMobileAdapter : WebPartMobileAdapter
{
	protected BusinessDataItemBuilder Control
	{
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		get
		{
			return ((WebPartMobileAdapter)this).Control as BusinessDataItemBuilder;
		}
	}

	protected override void OnPreRenderForMobile(EventArgs e)
	{
		((WebPartMobileAdapter)this).OnPreRenderForMobile(e);
		WebPartMobilePage mobilePage = ((WebPartMobileAdapter)this).MobilePage;
		if (mobilePage != null)
		{
			mobilePage.TargetWebPartPageTitle = Control.GetEntityNameMessage();
		}
	}

	[Obsolete("The System.Web.Mobile.dll assembly has been deprecated and should no longer be used. For information about how to develop ASP.NET mobile applications, see http://go.microsoft.com/fwlink/?LinkId=157231.")]
	protected override void CreateControlsForSummaryView()
	{
	}

	[Obsolete("The System.Web.Mobile.dll assembly has been deprecated and should no longer be used. For information about how to develop ASP.NET mobile applications, see http://go.microsoft.com/fwlink/?LinkId=157231.")]
	protected override void CreateControlsForDetailView()
	{
	}
}
