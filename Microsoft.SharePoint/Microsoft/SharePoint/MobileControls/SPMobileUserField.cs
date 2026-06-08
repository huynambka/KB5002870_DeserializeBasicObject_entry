using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.Security.Permissions;
using System.Web;
using System.Web.UI.MobileControls;
using Microsoft.SharePoint.Applications.GroupBoard.Utilities;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.MobileControls
{
	// Token: 0x020025F2 RID: 9714
	[Obsolete("The System.Web.Mobile.dll assembly has been deprecated and should no longer be used. For information about how to develop ASP.NET mobile applications, see http://go.microsoft.com/fwlink/?LinkId=157231.")]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public class SPMobileUserField : SPMobileLookupField
	{
		// Token: 0x170071F4 RID: 29172
		// (get) Token: 0x06017AC0 RID: 96960 RVA: 0x008FEA2D File Offset: 0x008FCC2D
		protected override string OptionNumberLimitKey
		{
			get
			{
				return "mobile_userfieldoptionnumberlimit";
			}
		}

		// Token: 0x170071F5 RID: 29173
		// (get) Token: 0x06017AC1 RID: 96961 RVA: 0x008FEA34 File Offset: 0x008FCC34
		protected override string OptionTextLengthLimitKey
		{
			get
			{
				return "mobile_userfieldoptiontextlimit";
			}
		}

		// Token: 0x170071F6 RID: 29174
		// (get) Token: 0x06017AC2 RID: 96962 RVA: 0x008FEA3B File Offset: 0x008FCC3B
		protected override string DisplaySelectionNumberLimitKey
		{
			get
			{
				return "mobile_multiuser_displaylimitforselectedusers";
			}
		}

		// Token: 0x170071F7 RID: 29175
		// (get) Token: 0x06017AC3 RID: 96963 RVA: 0x008FEA42 File Offset: 0x008FCC42
		protected virtual SPFieldUser UserField
		{
			get
			{
				return this.Field as SPFieldUser;
			}
		}

		// Token: 0x170071F8 RID: 29176
		// (get) Token: 0x06017AC4 RID: 96964 RVA: 0x008FEA4F File Offset: 0x008FCC4F
		public override int OptionCount
		{
			get
			{
				return this.EntityDictionary.Count;
			}
		}

		// Token: 0x06017AC5 RID: 96965 RVA: 0x008FEA5C File Offset: 0x008FCC5C
		protected override MobileControl CreateControlForNew()
		{
			MobileControl mobileControl = base.CreateControlForNew();
			if (this.ReadOnly)
			{
				return mobileControl;
			}
			Panel panel = new Panel
			{
				BreakAfter = false
			};
			mobileControl.BreakAfter = false;
			panel.Controls.Add(mobileControl);
			if (!this.UserField.AllowMultipleValues)
			{
				panel.Controls.Add(new SPMobileNoBreakSpace());
				panel.Controls.Add(this.PickerFormNavigationButton);
			}
			return panel;
		}

		// Token: 0x06017AC6 RID: 96966 RVA: 0x008FEACC File Offset: 0x008FCCCC
		protected override MobileControl CreateChoiceControl()
		{
			this.SelectionListControl.Items.Clear();
			if (!base.Required)
			{
				this.SelectionListControl.Items.Add(base.NoneOption);
			}
			int num = 0;
			foreach (int num2 in this.EntityDictionary.Keys)
			{
				if (base.OptionNumberLimit > 0 && num++ >= base.OptionNumberLimit)
				{
					break;
				}
				string text = this.EntityDictionary[num2];
				string ellipsisString = SPMobileUtility.GetEllipsisString(text, base.OptionTextLengthLimit);
				string text2 = Convert.ToString(num2, CultureInfo.InvariantCulture);
				if (!string.IsNullOrEmpty(ellipsisString) && !string.IsNullOrEmpty(text2))
				{
					string text3 = text2 + ";#" + text;
					MobileListItem mobileListItem = new MobileListItem(ellipsisString, text3);
					if (!this.Page.IsPostBack)
					{
						mobileListItem.Selected = num2.Equals(this.LookupId);
					}
					this.SelectionListControl.Items.Add(mobileListItem);
				}
			}
			this.InsertPickedUpUser();
			return this.SelectionListControl;
		}

		// Token: 0x170071F9 RID: 29177
		// (get) Token: 0x06017AC7 RID: 96967 RVA: 0x008FEC00 File Offset: 0x008FCE00
		internal Dictionary<int, string> EntityDictionary
		{
			get
			{
				if (this.m_entityDictionary == null)
				{
					this.m_entityDictionary = new Dictionary<int, string>();
					foreach (object obj in this.QueryEntities())
					{
						int num = 0;
						string text = null;
						SPUser spuser = obj as SPUser;
						if (spuser != null)
						{
							if (!spuser.LoginName.Equals("SHAREPOINT\\system"))
							{
								num = spuser.ID;
								text = spuser.Name;
							}
						}
						else
						{
							SPGroup spgroup = obj as SPGroup;
							if (spgroup != null)
							{
								num = spgroup.ID;
								text = spgroup.Name;
							}
						}
						if (num != 0)
						{
							this.m_entityDictionary.Add(num, text);
						}
					}
				}
				return this.m_entityDictionary;
			}
		}

		// Token: 0x06017AC8 RID: 96968 RVA: 0x008FECCC File Offset: 0x008FCECC
		private void InsertPickedUpUser()
		{
			string text = base.MobilePage.HiddenVariables[this.SelectionListControl.ID] as string;
			if (!string.IsNullOrEmpty(text))
			{
				SPMobileUtility.InsertAsFirstUserItem(this.SelectionListControl, text, base.OptionTextLengthLimit);
				return;
			}
			if (this.ItemFieldValue != null)
			{
				string text2 = Convert.ToString(this.ItemFieldValue, CultureInfo.InvariantCulture);
				int num = GroupBoardMobileUtility.ExtractUserIdAsInt(text2);
				if (num > 0)
				{
					string text3 = this.EntityDictionary[num];
					string text4 = Convert.ToString(num, CultureInfo.InvariantCulture);
					string text5 = text4 + ";#" + text3;
					SPMobileUtility.InsertAsFirstListItem(this.SelectionListControl, text3, text5, base.OptionTextLengthLimit);
				}
			}
		}

		// Token: 0x170071FA RID: 29178
		// (get) Token: 0x06017AC9 RID: 96969 RVA: 0x008FED78 File Offset: 0x008FCF78
		protected SPMobileSelectPeoplePickerFormButton PickerFormNavigationButton
		{
			get
			{
				if (this.m_pickerFormNavigationButton == null)
				{
					string @string = SPResource.GetString("MobilePeoplePickerNavigationText", new object[0]);
					this.m_pickerFormNavigationButton = new SPMobileSelectPeoplePickerFormButton();
					this.m_pickerFormNavigationButton.Text = @string;
					this.m_pickerFormNavigationButton.BreakAfter = false;
					if (this.UserField != null)
					{
						this.m_pickerFormNavigationButton.TargetControlId = (this.ReadOnly ? this.LabelControl.ID : this.SelectionListControl.ID);
						this.m_pickerFormNavigationButton.IsPeopleOnly = this.UserField.SelectionMode == SPFieldUserSelectionMode.PeopleOnly;
						this.m_pickerFormNavigationButton.SelectionGroup = this.UserField.SelectionGroup;
					}
				}
				return this.m_pickerFormNavigationButton;
			}
		}

		// Token: 0x06017ACA RID: 96970 RVA: 0x008FEE2C File Offset: 0x008FD02C
		protected virtual IList QueryEntities()
		{
			ArrayList arrayList = new ArrayList();
			SPGroup spgroup = null;
			SPGroupCollection spgroupCollection = null;
			SPUserCollection spuserCollection = null;
			if (this.UserField.SelectionGroup > 0)
			{
				try
				{
					spgroup = this.Web.SiteGroups.GetByID(this.UserField.SelectionGroup);
					spuserCollection = spgroup.Users;
					goto IL_005A;
				}
				catch (ArgumentException)
				{
					goto IL_005A;
				}
			}
			spgroupCollection = this.Web.SiteGroups;
			spuserCollection = this.Web.SiteUsers;
			IL_005A:
			if (this.UserField.SelectionMode == SPFieldUserSelectionMode.PeopleAndGroups)
			{
				if (spgroup != null)
				{
					arrayList.Add(spgroup);
				}
				else if (spgroupCollection != null)
				{
					arrayList.AddRange(spgroupCollection);
				}
			}
			if (spuserCollection != null)
			{
				arrayList.AddRange(spuserCollection);
			}
			return arrayList;
		}

		// Token: 0x170071FB RID: 29179
		// (get) Token: 0x06017ACB RID: 96971 RVA: 0x008FEED4 File Offset: 0x008FD0D4
		protected override SPField LookupField
		{
			get
			{
				if (this.List.DoesUserHavePermissionsForUI(SPBasePermissions.BrowseUserInfo))
				{
					return base.LookupField;
				}
				return null;
			}
		}

		// Token: 0x0400F29D RID: 62109
		private Dictionary<int, string> m_entityDictionary;

		// Token: 0x0400F29E RID: 62110
		private SPMobileSelectPeoplePickerFormButton m_pickerFormNavigationButton;
	}
}
