using System;
using System.ComponentModel;
using System.Security.Permissions;
using System.Web;
using System.Web.UI.MobileControls;
using Microsoft.SharePoint.MobileControls;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Applications.GroupBoard.MobileControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[EditorBrowsable(EditorBrowsableState.Never)]
[Obsolete("The System.Web.Mobile.dll assembly has been deprecated and should no longer be used. For information about how to develop ASP.NET mobile applications, see http://go.microsoft.com/fwlink/?LinkId=157231.")]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class SPMobileGroupBoardEventListRecurrenceIcon : SPMobileComponent
{
	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnLoad(EventArgs e)
	{
		base.OnLoad(e);
		DataBind();
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void CreateChildControls()
	{
		Controls.Clear();
		if (SPMobileUtility.GetBooleanFieldValue(Item, "fRecurrence"))
		{
			Controls.Add(new Image
			{
				ImageUrl = SPMobileUtility.ItemMobileRecurrentIcon,
				BreakAfter = false
			});
		}
		else if (SPMobileUtility.GetBooleanFieldValue(Item, "fRecurrenceException"))
		{
			Controls.Add(new Image
			{
				ImageUrl = SPMobileUtility.ItemMobileRecurrentExceptionIcon,
				BreakAfter = false
			});
		}
	}
}
