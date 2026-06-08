using System;
using System.Collections;
using System.Collections.Generic;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Mobile.Controls;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.Mobile.WebControls
{
	// Token: 0x02002539 RID: 9529
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public class SPMobileUserField : SPMobileBaseTextField
	{
		// Token: 0x06017669 RID: 95849 RVA: 0x008EDD04 File Offset: 0x008EBF04
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void OnInit(EventArgs e)
		{
			base.OnInit(e);
			if (this.PageType == PAGETYPE.PAGE_EDITFORM || this.PageType == PAGETYPE.PAGE_NEWFORM)
			{
				SPMobilePage spmobilePage = this.Page as SPMobilePage;
				if (spmobilePage != null)
				{
					spmobilePage.ActivateScriptOnDemandSupport();
				}
				if (this.Page.IsPostBack)
				{
					if (SPMobileUtility.IsIExplorer(this.Context.Request.Browser))
					{
						UserField userField = this.UserFieldControl as UserField;
						if (userField != null && userField.PeoplePicker != null)
						{
							userField.PeoplePicker.EnableBrowse = false;
							userField.PeoplePicker.ShowButtons = false;
							return;
						}
					}
					else
					{
						ClientPeoplePicker clientPeoplePicker = this.UserFieldControl as ClientPeoplePicker;
						if (clientPeoplePicker != null)
						{
							clientPeoplePicker.AllowMultipleEntities = this.UserField.AllowMultipleValues;
							clientPeoplePicker.PrincipalAccountType = this.UserField.PrincipalAccountType;
							clientPeoplePicker.Required = this.UserField.Required;
							clientPeoplePicker.AutoFillEnabled = false;
							clientPeoplePicker.InitialHelpText = " ";
						}
					}
				}
			}
		}

		// Token: 0x0601766A RID: 95850 RVA: 0x008EDDF0 File Offset: 0x008EBFF0
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void OnPreRender(EventArgs e)
		{
			base.OnPreRender(e);
			if (this.PageType == PAGETYPE.PAGE_EDITFORM || this.PageType == PAGETYPE.PAGE_NEWFORM)
			{
				if (SPMobileUtility.IsIExplorer(this.Context.Request.Browser))
				{
					UserField userField = this.UserFieldControl as UserField;
					if (userField != null && userField.PeoplePicker != null)
					{
						userField.PeoplePicker.EnableBrowse = false;
						userField.PeoplePicker.ShowButtons = false;
						return;
					}
				}
				else
				{
					ClientPeoplePicker clientPeoplePicker = this.UserFieldControl as ClientPeoplePicker;
					if (clientPeoplePicker != null)
					{
						clientPeoplePicker.AllowMultipleEntities = this.UserField.AllowMultipleValues;
						clientPeoplePicker.PrincipalAccountType = this.UserField.PrincipalAccountType;
						clientPeoplePicker.Required = this.UserField.Required;
						clientPeoplePicker.AutoFillEnabled = false;
						clientPeoplePicker.InitialHelpText = " ";
					}
				}
			}
		}

		// Token: 0x17007002 RID: 28674
		// (get) Token: 0x0601766B RID: 95851 RVA: 0x008EDEB4 File Offset: 0x008EC0B4
		protected virtual SPFieldUser UserField
		{
			get
			{
				return this.Field as SPFieldUser;
			}
		}

		// Token: 0x17007003 RID: 28675
		// (get) Token: 0x0601766C RID: 95852 RVA: 0x008EDEC4 File Offset: 0x008EC0C4
		protected virtual Control UserFieldControl
		{
			get
			{
				if (this.m_UserFieldControl == null)
				{
					if (SPMobileUtility.IsIExplorer(this.Context.Request.Browser))
					{
						this.m_UserFieldControl = new UserField
						{
							FieldName = this.InternalName
						};
						this.m_UserFieldControl.ID = this.Field.InternalName + "_UserField";
					}
					else
					{
						ClientPeoplePicker clientPeoplePicker = new ClientPeoplePicker();
						this.m_UserFieldControl = clientPeoplePicker;
						this.m_UserFieldControl.ID = this.Field.InternalName + "_PeoplePicker";
					}
				}
				return this.m_UserFieldControl;
			}
		}

		// Token: 0x0601766D RID: 95853 RVA: 0x008EDF60 File Offset: 0x008EC160
		protected override Control CreateControlForNew()
		{
			if (this.Field == null)
			{
				return null;
			}
			Microsoft.SharePoint.Mobile.Controls.Panel panel = new Microsoft.SharePoint.Mobile.Controls.Panel
			{
				BreakAfter = false
			};
			panel.Controls.Add(this.UserFieldControl);
			return panel;
		}

		// Token: 0x0601766E RID: 95854 RVA: 0x008EDF98 File Offset: 0x008EC198
		protected override Control CreateControlForEdit()
		{
			Control control = this.CreateControlForNew();
			if (this.Item != null && this.Field != null && !this.Page.IsPostBack)
			{
				object obj = this.Item[this.InternalName];
				if (!SPMobileUtility.IsIExplorer(this.Context.Request.Browser))
				{
					ClientPeoplePicker clientPeoplePicker = this.UserFieldControl as ClientPeoplePicker;
					if (clientPeoplePicker != null && obj != null)
					{
						clientPeoplePicker.InitialUserAccounts = this.Field.GetFieldValueAsText(obj);
					}
				}
			}
			return control;
		}

		// Token: 0x0601766F RID: 95855 RVA: 0x008EE017 File Offset: 0x008EC217
		protected override BaseValidator[] CreateValidators()
		{
			return null;
		}

		// Token: 0x17007004 RID: 28676
		// (get) Token: 0x06017670 RID: 95856 RVA: 0x008EE01C File Offset: 0x008EC21C
		public override object PostValue
		{
			get
			{
				string text = "";
				ArrayList arrayList;
				if (SPMobileUtility.IsIExplorer(this.Context.Request.Browser))
				{
					arrayList = ((UserField)this.UserFieldControl).PeoplePicker.ResolvedEntities;
				}
				else
				{
					arrayList = ((ClientPeoplePicker)this.UserFieldControl).ResolvedEntities;
				}
				if (arrayList.Count > 0)
				{
					SPFieldUser spfieldUser = (SPFieldUser)this.Field;
					if (!spfieldUser.AllowMultipleValues)
					{
						PickerEntity pickerEntity = (PickerEntity)arrayList[0];
						string text2 = pickerEntity.EntityData[PeopleEditor.PeopleInfo.SPUserId] as string;
						string text3 = pickerEntity.EntityData[PeopleEditor.PeopleInfo.SPGroupId] as string;
						if (!string.IsNullOrEmpty(text2))
						{
							text = text2;
						}
						else if (!string.IsNullOrEmpty(text3))
						{
							text = text3;
						}
						else
						{
							text = "-1;#" + pickerEntity.Key;
						}
					}
					else
					{
						List<string> list = new List<string>();
						foreach (object obj in arrayList)
						{
							PickerEntity pickerEntity2 = (PickerEntity)obj;
							string text4 = "-1";
							string text5 = pickerEntity2.EntityData[PeopleEditor.PeopleInfo.SPUserId] as string;
							string text6 = pickerEntity2.EntityData[PeopleEditor.PeopleInfo.SPGroupId] as string;
							if (!string.IsNullOrEmpty(text5))
							{
								text4 = text5;
							}
							else if (!string.IsNullOrEmpty(text6))
							{
								text4 = text6;
							}
							list.Add(text4);
							list.Add(pickerEntity2.Key);
						}
						text = SPUtility.ConvertMultiColumnValueToString(list, false);
					}
				}
				return text;
			}
		}

		// Token: 0x0400F1A0 RID: 61856
		private Control m_UserFieldControl;
	}
}
