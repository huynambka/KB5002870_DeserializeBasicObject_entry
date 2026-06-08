using System;
using System.Security.Permissions;
using System.Web;
using Microsoft.SharePoint.Applications.GroupBoard.Utilities;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.MobileControls
{
	// Token: 0x02002694 RID: 9876
	[Obsolete("The System.Web.Mobile.dll assembly has been deprecated and should no longer be used. For information about how to develop ASP.NET mobile applications, see http://go.microsoft.com/fwlink/?LinkId=157231.")]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public sealed class SPMobileCalendarViewSelectPersonButton : SPMobileSelectPersonButton
	{
		// Token: 0x06017DE2 RID: 97762 RVA: 0x009097F4 File Offset: 0x009079F4
		protected override void OnClick(object sender, EventArgs e)
		{
			if (base.SearchResultPane.SearchResultList.Selection == null)
			{
				base.SearchResultPane.ResultMessageLabel.Text = SPResource.GetString("MobileNoPeopleToSaveMessage", new object[0]);
				return;
			}
			string text = SPMobileUtility.GetViewUrl(this.List, this.View);
			if (!string.IsNullOrEmpty(text))
			{
				DateTime currentDate = GroupBoardMobileUtility.GetCurrentDate();
				text = GroupBoardMobileUtility.AppendDate(text, currentDate);
				string value = base.SearchResultPane.SearchResultList.Selection.Value;
				text = GroupBoardMobileUtility.AppendUserId(text, value);
				SPMobileUtility.Redirect(text, SPRedirectFlags.DoNotEncodeUrl, this.Context);
			}
		}
	}
}
