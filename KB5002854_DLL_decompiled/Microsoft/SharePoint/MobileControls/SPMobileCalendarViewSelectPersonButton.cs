using System;
using System.Security.Permissions;
using System.Web;
using Microsoft.SharePoint.Applications.GroupBoard.Utilities;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.MobileControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[Obsolete("The System.Web.Mobile.dll assembly has been deprecated and should no longer be used. For information about how to develop ASP.NET mobile applications, see http://go.microsoft.com/fwlink/?LinkId=157231.")]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class SPMobileCalendarViewSelectPersonButton : SPMobileSelectPersonButton
{
	protected override void OnClick(object sender, EventArgs e)
	{
		if (base.SearchResultPane.SearchResultList.Selection == null)
		{
			base.SearchResultPane.ResultMessageLabel.Text = SPResource.GetString("MobileNoPeopleToSaveMessage");
			return;
		}
		string viewUrl = SPMobileUtility.GetViewUrl(List, View);
		if (!string.IsNullOrEmpty(viewUrl))
		{
			DateTime currentDate = GroupBoardMobileUtility.GetCurrentDate();
			viewUrl = GroupBoardMobileUtility.AppendDate(viewUrl, currentDate);
			string value = base.SearchResultPane.SearchResultList.Selection.Value;
			viewUrl = GroupBoardMobileUtility.AppendUserId(viewUrl, value);
			SPMobileUtility.Redirect(viewUrl, SPRedirectFlags.DoNotEncodeUrl, Context);
		}
	}
}
