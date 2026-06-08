using System;
using System.Globalization;
using System.Security.Permissions;
using System.Web;
using System.Web.UI.MobileControls;
using Microsoft.SharePoint.Applications.GroupBoard.MobileControls;
using Microsoft.SharePoint.Applications.GroupBoard.Utilities;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.MobileControls
{
	// Token: 0x02002697 RID: 9879
	[Obsolete("The System.Web.Mobile.dll assembly has been deprecated and should no longer be used. For information about how to develop ASP.NET mobile applications, see http://go.microsoft.com/fwlink/?LinkId=157231.")]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public class SPMobileEventsViewPeoplePicker : SPMobileComponent
	{
		// Token: 0x17007347 RID: 29511
		// (get) Token: 0x06017DEE RID: 97774 RVA: 0x00909A31 File Offset: 0x00907C31
		// (set) Token: 0x06017DEF RID: 97775 RVA: 0x00909A48 File Offset: 0x00907C48
		public override bool Visible
		{
			[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
			get
			{
				return this.List != null && this.List.EnablePeopleSelector;
			}
			[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
			set
			{
				base.Visible = value;
			}
		}

		// Token: 0x17007348 RID: 29512
		// (get) Token: 0x06017DF0 RID: 97776 RVA: 0x00909A54 File Offset: 0x00907C54
		public SPMobileSelectionList PeopleList
		{
			get
			{
				if (this.m_peopleList == null)
				{
					this.m_peopleList = new SPMobileSelectionList
					{
						ID = this.ID + "__PeopleList",
						BreakAfter = false
					};
				}
				return this.m_peopleList;
			}
		}

		// Token: 0x17007349 RID: 29513
		// (get) Token: 0x06017DF1 RID: 97777 RVA: 0x00909A9C File Offset: 0x00907C9C
		protected SPMobileSelectPeoplePickerFormButton PeoplePickerNavigationButton
		{
			get
			{
				if (this.m_pickerButton == null)
				{
					string @string = SPResource.GetString("MobilePeoplePickerNavigationText", new object[0]);
					this.m_pickerButton = new SPMobileSelectPeoplePickerFormButton
					{
						Text = @string,
						TargetControlId = this.PeopleList.ID,
						BreakAfter = this.BreakAfter
					};
				}
				return this.m_pickerButton;
			}
		}

		// Token: 0x06017DF2 RID: 97778 RVA: 0x00909AF9 File Offset: 0x00907CF9
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void OnInit(EventArgs e)
		{
			base.OnInit(e);
			this.CreatePeopleListControl();
			this.Controls.Add(new SPMobileNoBreakSpace());
			this.Controls.Add(this.PeoplePickerNavigationButton);
		}

		// Token: 0x1700734A RID: 29514
		// (get) Token: 0x06017DF3 RID: 97779 RVA: 0x00909B29 File Offset: 0x00907D29
		internal bool ExceedsUserNumberLimit
		{
			get
			{
				return this.OptionNumberLimit != 0 && this.Web.SiteUsers.Count > this.OptionNumberLimit;
			}
		}

		// Token: 0x06017DF4 RID: 97780 RVA: 0x00909B50 File Offset: 0x00907D50
		private void CreatePeopleListControl()
		{
			if (SPUtility.IsAnonymousAccess)
			{
				return;
			}
			int currentUserId = GroupBoardMobileUtility.GetCurrentUserId();
			if (currentUserId == -1 || this.ExceedsUserNumberLimit)
			{
				this.Controls.Add(new SPMobileGroupBoardUserLabel
				{
					BreakAfter = false
				});
				return;
			}
			foreach (object obj in this.Web.SiteUsers)
			{
				SPUser spuser = (SPUser)obj;
				if (spuser != null && !string.IsNullOrEmpty(spuser.Name))
				{
					string name = spuser.Name;
					string text = Convert.ToString(spuser.ID, CultureInfo.InvariantCulture);
					if (!string.IsNullOrEmpty(text))
					{
						string text2 = text + ";#" + name;
						MobileListItem mobileListItem = new MobileListItem(spuser.Name, text2);
						if (!this.Page.IsPostBack)
						{
							mobileListItem.Selected = spuser.ID == currentUserId;
						}
						this.PeopleList.Items.Add(mobileListItem);
					}
				}
			}
			this.Controls.Add(this.PeopleList);
		}

		// Token: 0x1700734B RID: 29515
		// (get) Token: 0x06017DF5 RID: 97781 RVA: 0x00909C78 File Offset: 0x00907E78
		private int OptionNumberLimit
		{
			get
			{
				return SPMobileUtility.GetMobileConfigValueAsInt(this.Web, "mobile_userfieldoptionnumberlimit");
			}
		}

		// Token: 0x0400F334 RID: 62260
		private SPMobileSelectionList m_peopleList;

		// Token: 0x0400F335 RID: 62261
		private SPMobileSelectPeoplePickerFormButton m_pickerButton;
	}
}
