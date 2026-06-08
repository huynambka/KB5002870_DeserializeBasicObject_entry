using System;
using System.ComponentModel;
using System.Globalization;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Web.UI.MobileControls;
using Microsoft.SharePoint.Applications.GroupBoard.Utilities;
using Microsoft.SharePoint.MobileControls;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Applications.GroupBoard.MobileControls
{
	// Token: 0x020034EE RID: 13550
	[EditorBrowsable(EditorBrowsableState.Never)]
	[Obsolete("The System.Web.Mobile.dll assembly has been deprecated and should no longer be used. For information about how to develop ASP.NET mobile applications, see http://go.microsoft.com/fwlink/?LinkId=157231.")]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public class SPMobileGroupBoardDateTimeRefreshButton : SPMobileButtonNavigation
	{
		// Token: 0x1700A28F RID: 41615
		// (get) Token: 0x0601F97E RID: 129406 RVA: 0x00AF74CE File Offset: 0x00AF56CE
		// (set) Token: 0x0601F97F RID: 129407 RVA: 0x00AF74D6 File Offset: 0x00AF56D6
		public string TargetDateTimeInputId { get; set; }

		// Token: 0x1700A290 RID: 41616
		// (get) Token: 0x0601F980 RID: 129408 RVA: 0x00AF74DF File Offset: 0x00AF56DF
		// (set) Token: 0x0601F981 RID: 129409 RVA: 0x00AF74E7 File Offset: 0x00AF56E7
		public string TargetPeoplePickerId { get; set; }

		// Token: 0x1700A291 RID: 41617
		// (get) Token: 0x0601F982 RID: 129410 RVA: 0x00AF74F0 File Offset: 0x00AF56F0
		protected SPMobileGroupBoardDateTimeInput TargetDateTimeInput
		{
			get
			{
				if (this.m_targetDateTimeInput == null)
				{
					Control control = SPMobileUtility.FindControl(this.TargetDateTimeInputId, base.Form);
					if (control != null)
					{
						this.m_targetDateTimeInput = control as SPMobileGroupBoardDateTimeInput;
					}
				}
				return this.m_targetDateTimeInput;
			}
		}

		// Token: 0x1700A292 RID: 41618
		// (get) Token: 0x0601F983 RID: 129411 RVA: 0x00AF752C File Offset: 0x00AF572C
		protected SPMobileEventsViewPeoplePicker TargetPeoplePicker
		{
			get
			{
				if (this.m_targetPeoplePicker == null)
				{
					Control control = SPMobileUtility.FindControl(this.TargetPeoplePickerId, base.Form);
					if (control != null)
					{
						this.m_targetPeoplePicker = control as SPMobileEventsViewPeoplePicker;
					}
				}
				return this.m_targetPeoplePicker;
			}
		}

		// Token: 0x0601F984 RID: 129412 RVA: 0x00AF7568 File Offset: 0x00AF5768
		protected override void OnClick(object sender, EventArgs e)
		{
			if (this.TargetDate == null)
			{
				return;
			}
			string text = SPMobileUtility.GetMobileViewPageUrl(this.List, this.View, this.Web);
			text = GroupBoardMobileUtility.AppendDate(text, (DateTime)this.TargetDate);
			if (this.TargetPeoplePicker != null)
			{
				string text2 = string.Empty;
				MobileListItem selection = this.TargetPeoplePicker.PeopleList.Selection;
				if (selection != null)
				{
					text2 = GroupBoardMobileUtility.ExtractUserId(selection.Value);
				}
				else if (!SPUtility.IsAnonymousAccess)
				{
					int currentUserId = GroupBoardMobileUtility.GetCurrentUserId();
					text2 = Convert.ToString(currentUserId, CultureInfo.InvariantCulture);
				}
				text = GroupBoardMobileUtility.AppendUserId(text, text2);
			}
			if (base.MobilePage.IsValid)
			{
				SPMobileUtility.Redirect(text, SPRedirectFlags.DoNotEncodeUrl, this.Context);
			}
		}

		// Token: 0x1700A293 RID: 41619
		// (get) Token: 0x0601F985 RID: 129413 RVA: 0x00AF7615 File Offset: 0x00AF5815
		private object TargetDate
		{
			get
			{
				if (this.TargetDateTimeInput == null || !(this.TargetDateTimeInput.ParsedDateTime is DateTime))
				{
					return null;
				}
				return this.TargetDateTimeInput.ParsedDateTime;
			}
		}

		// Token: 0x1700A294 RID: 41620
		// (get) Token: 0x0601F986 RID: 129414 RVA: 0x00AF763E File Offset: 0x00AF583E
		protected override bool DisplayNavigation
		{
			get
			{
				return true;
			}
		}

		// Token: 0x04019E0E RID: 105998
		private SPMobileGroupBoardDateTimeInput m_targetDateTimeInput;

		// Token: 0x04019E0F RID: 105999
		private SPMobileEventsViewPeoplePicker m_targetPeoplePicker;
	}
}
