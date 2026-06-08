using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.Security.Permissions;
using System.Text;
using System.Web;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.WebControls
{
	// Token: 0x020022AD RID: 8877
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	public class UserField : BaseFieldControl
	{
		// Token: 0x170067AD RID: 26541
		// (get) Token: 0x06015CC0 RID: 89280 RVA: 0x00859F3E File Offset: 0x0085813E
		protected override string DefaultTemplateName
		{
			get
			{
				return "UserField";
			}
		}

		// Token: 0x170067AE RID: 26542
		// (get) Token: 0x06015CC1 RID: 89281 RVA: 0x00859F45 File Offset: 0x00858145
		// (set) Token: 0x06015CC2 RID: 89282 RVA: 0x00859F75 File Offset: 0x00858175
		public override string CssClass
		{
			get
			{
				if (this.m_cssClass == null)
				{
					if (base.IsInInlineEditMode)
					{
						this.m_cssClass = "ms-usereditorinline";
					}
					else
					{
						this.m_cssClass = "ms-usereditor";
					}
				}
				return this.m_cssClass;
			}
			set
			{
				this.m_cssClass = value;
			}
		}

		// Token: 0x170067AF RID: 26543
		// (get) Token: 0x06015CC3 RID: 89283 RVA: 0x00859F7E File Offset: 0x0085817E
		// (set) Token: 0x06015CC4 RID: 89284 RVA: 0x00859F86 File Offset: 0x00858186
		public bool NoCAML
		{
			get
			{
				return this.m_noCAML;
			}
			set
			{
				this.m_noCAML = value;
			}
		}

		// Token: 0x170067B0 RID: 26544
		// (get) Token: 0x06015CC5 RID: 89285 RVA: 0x00859F8F File Offset: 0x0085818F
		private bool DoesUserHavePermissionToUsePeopleEditor
		{
			get
			{
				return this.Web.DoesUserHavePermissions(SPBasePermissions.BrowseUserInfo) && (this.m_group == null || this.m_group.CanCurrentUserViewMembership);
			}
		}

		// Token: 0x170067B1 RID: 26545
		// (get) Token: 0x06015CC6 RID: 89286 RVA: 0x00859FBB File Offset: 0x008581BB
		// (set) Token: 0x06015CC7 RID: 89287 RVA: 0x00859FD7 File Offset: 0x008581D7
		public bool AugmentEntitiesFromUserInfo
		{
			get
			{
				if (this.m_peopleEditor == null)
				{
					return this.augmentEntitiesFromUserInfo;
				}
				return this.m_peopleEditor.AugmentEntitiesFromUserInfo;
			}
			set
			{
				if (this.m_peopleEditor == null)
				{
					this.augmentEntitiesFromUserInfo = value;
					return;
				}
				this.m_peopleEditor.AugmentEntitiesFromUserInfo = value;
			}
		}

		// Token: 0x170067B2 RID: 26546
		// (get) Token: 0x06015CC8 RID: 89288 RVA: 0x00859FF8 File Offset: 0x008581F8
		// (set) Token: 0x06015CC9 RID: 89289 RVA: 0x0085A1B4 File Offset: 0x008583B4
		public override object Value
		{
			get
			{
				this.EnsureChildControls();
				if (base.ControlMode == SPControlMode.Display)
				{
					return this.ItemFieldValue;
				}
				if (!this.DoesUserHavePermissionToUsePeopleEditor)
				{
					return this.m_hiddenFieldValue.Value;
				}
				string text = "";
				if (this.Page.IsPostBack)
				{
					this.m_peopleEditor.Validate();
				}
				ArrayList resolvedEntities = this.m_peopleEditor.ResolvedEntities;
				if (resolvedEntities.Count > 0)
				{
					SPFieldUser spfieldUser = (SPFieldUser)this.Field;
					if (!spfieldUser.AllowMultipleValues)
					{
						PickerEntity pickerEntity = (PickerEntity)resolvedEntities[0];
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
						foreach (object obj in resolvedEntities)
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
			set
			{
				this.EnsureChildControls();
				SPFieldUser spfieldUser = (SPFieldUser)this.Field;
				SPFieldUserValue spfieldUserValue = null;
				SPFieldUserValueCollection spfieldUserValueCollection = null;
				List<int> list = new List<int>();
				if (!spfieldUser.AllowMultipleValues)
				{
					spfieldUserValue = value as SPFieldUserValue;
					if (spfieldUserValue == null)
					{
						string text = value as string;
						if (text != null)
						{
							spfieldUserValue = new SPFieldUserValue(this.Web, text);
						}
					}
					if (spfieldUserValue != null)
					{
						list.Add(spfieldUserValue.LookupId);
						this.m_hiddenFieldValue.Value = spfieldUserValue.ToString();
					}
				}
				else
				{
					spfieldUserValueCollection = value as SPFieldUserValueCollection;
					if (spfieldUserValueCollection == null)
					{
						string text2 = value as string;
						if (text2 != null)
						{
							spfieldUserValueCollection = new SPFieldUserValueCollection(this.Web, text2);
						}
					}
					if (spfieldUserValueCollection != null)
					{
						foreach (SPFieldUserValue spfieldUserValue2 in spfieldUserValueCollection)
						{
							list.Add(spfieldUserValue2.LookupId);
						}
						this.m_hiddenFieldValue.Value = spfieldUserValueCollection.ToString();
					}
				}
				if (this.DoesUserHavePermissionToUsePeopleEditor)
				{
					IDictionary<int, SPPrincipalInfo> principalInfoByIds = SPUtility.GetPrincipalInfoByIds(this.Web, list);
					ArrayList arrayList = new ArrayList();
					foreach (int num in list)
					{
						if (principalInfoByIds.ContainsKey(num))
						{
							SPPrincipalInfo spprincipalInfo = principalInfoByIds[num];
							PickerEntity pickerEntity = PeopleEditor.ConvertPrincipalInfoToPickerEntity(spprincipalInfo);
							pickerEntity.IsResolved = true;
							arrayList.Add(pickerEntity);
						}
					}
					if (list.Count != arrayList.Count)
					{
						if (spfieldUserValue != null && spfieldUserValue.LookupValue != null)
						{
							arrayList.Add(new PickerEntity
							{
								Key = spfieldUserValue.LookupValue
							});
						}
						else if (spfieldUserValueCollection != null)
						{
							foreach (SPFieldUserValue spfieldUserValue3 in spfieldUserValueCollection)
							{
								if (!principalInfoByIds.ContainsKey(spfieldUserValue3.LookupId) && spfieldUserValue3.LookupValue != null)
								{
									arrayList.Add(new PickerEntity
									{
										Key = spfieldUserValue3.LookupValue
									});
								}
							}
						}
					}
					if (arrayList.Count > 0)
					{
						this.m_peopleEditor.UpdateEntities(arrayList);
					}
				}
			}
		}

		// Token: 0x170067B3 RID: 26547
		// (get) Token: 0x06015CCA RID: 89290 RVA: 0x0085A404 File Offset: 0x00858604
		internal PeopleEditor PeoplePicker
		{
			get
			{
				return this.m_peopleEditor;
			}
		}

		// Token: 0x170067B4 RID: 26548
		// (get) Token: 0x06015CCB RID: 89291 RVA: 0x0085A40C File Offset: 0x0085860C
		internal string DisplayText
		{
			get
			{
				if (this.m_peopleEditor != null)
				{
					StringBuilder stringBuilder = new StringBuilder();
					bool flag = true;
					foreach (object obj in this.m_peopleEditor.ResolvedEntities)
					{
						PickerEntity pickerEntity = (PickerEntity)obj;
						if (!flag)
						{
							stringBuilder.Append("; ");
						}
						else
						{
							flag = false;
						}
						stringBuilder.Append(pickerEntity.DisplayText);
					}
					return stringBuilder.ToString();
				}
				return string.Empty;
			}
		}

		// Token: 0x06015CCC RID: 89292 RVA: 0x0085A4A4 File Offset: 0x008586A4
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		public override void Focus()
		{
			if (base.InDesign)
			{
				return;
			}
			this.EnsureChildControls();
		}

		// Token: 0x06015CCD RID: 89293 RVA: 0x0085A4B8 File Offset: 0x008586B8
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void CreateChildControls()
		{
			if (base.IsFieldValueCached)
			{
				base.CreateChildControls();
				return;
			}
			if (this.Field == null)
			{
				return;
			}
			base.CreateChildControls();
			if (base.ControlMode == SPControlMode.Display)
			{
				return;
			}
			this.m_hiddenFieldValue = (HtmlInputHidden)this.TemplateContainer.FindControl("HiddenUserFieldValue");
			this.m_peopleEditor = (PeopleEditor)this.TemplateContainer.FindControl("UserField");
			if (this.m_peopleEditor == null)
			{
				throw new ArgumentException(SPResource.GetString("InvalidControlTemplate", new object[] { "UserField" }));
			}
			this.m_peopleEditor.AugmentEntitiesFromUserInfo = this.augmentEntitiesFromUserInfo;
			this.m_peopleEditor.TabIndex = this.TabIndex;
			this.m_peopleEditor.CssClass = this.CssClass;
			this.m_peopleEditor.ValidatorEnabled = true;
			this.m_peopleEditor.Rows = 1;
			SPFieldUser spfieldUser = (SPFieldUser)this.Field;
			this.m_peopleEditor.MultiSelect = spfieldUser.AllowMultipleValues;
			if (string.IsNullOrEmpty(this.Field.Description) && spfieldUser.AllowMultipleValues)
			{
				this.m_peopleEditor.InputDescription = SPResource.GetString("MultiUserFieldDefaultDescription", new object[0]);
			}
			else
			{
				this.m_peopleEditor.InputDescription = this.Field.Description;
			}
			this.m_peopleEditor.AllowEmpty = !spfieldUser.Required;
			string text = null;
			this.m_group = spfieldUser.SelectionGroupObject;
			if (this.m_group != null)
			{
				text = this.m_group.Name;
			}
			if (!string.IsNullOrEmpty(text))
			{
				this.m_peopleEditor.SharePointGroup = text;
			}
			this.m_peopleEditor.SelectionSet = spfieldUser.PrincipalAccountType;
			this.m_peopleEditor.ValidateResolvedEntity = false;
		}

		// Token: 0x06015CCE RID: 89294 RVA: 0x0085A668 File Offset: 0x00858868
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void Render(HtmlTextWriter output)
		{
			if (base.InDesign && base.ControlMode != SPControlMode.Display)
			{
				StringBuilder stringBuilder = new StringBuilder();
				if (this.m_peopleEditor != null)
				{
					foreach (object obj in this.m_peopleEditor.ResolvedEntities)
					{
						PickerEntity pickerEntity = (PickerEntity)obj;
						if (stringBuilder.Length > 0)
						{
							stringBuilder.Append(this.m_peopleEditor.EntitySeparator);
						}
						stringBuilder.Append(pickerEntity.DisplayText);
					}
				}
				string text = string.Format(CultureInfo.InvariantCulture, this.DesignTimeHtml, new object[]
				{
					SPHttpUtility.HtmlEncode(stringBuilder.ToString()),
					SPHttpUtility.HtmlEncode(this.Field.Description)
				});
				output.Write(text);
				return;
			}
			SPFieldUser spfieldUser = this.Field as SPFieldUser;
			if (this.m_noCAML && SPUtility.IsCompatibilityLevel15Up && spfieldUser != null)
			{
				output.Write(spfieldUser.GetFieldValueAsHtml(this.Value));
				return;
			}
			base.Render(output);
		}

		// Token: 0x0400E051 RID: 57425
		private PeopleEditor m_peopleEditor;

		// Token: 0x0400E052 RID: 57426
		private HtmlInputHidden m_hiddenFieldValue;

		// Token: 0x0400E053 RID: 57427
		private SPGroup m_group;

		// Token: 0x0400E054 RID: 57428
		private bool m_noCAML;

		// Token: 0x0400E055 RID: 57429
		private string m_cssClass;

		// Token: 0x0400E056 RID: 57430
		private bool augmentEntitiesFromUserInfo;

		// Token: 0x0400E057 RID: 57431
		private string DesignTimeHtml = string.Concat(new string[]
		{
			"\r\n<table class='ms-usereditor' cellspacing='0' cellpadding='0' border='0'>\r\n    <tr>\r\n        <td width='90%'>\r\n            <input type='text' class='ms-input' size='55' value='{0}'/>\r\n        </td>\r\n        <td>\r\n            <input type='image' name='checkNames' src='/",
			SPUtility.ContextLayoutsFolder,
			"/images/checknames.png' />\r\n        </td>\r\n        <td>\r\n            <input type='image' name='browse' id='browse' src='/",
			SPUtility.ContextLayoutsFolder,
			"/images/addressbook.gif' />\r\n        </td>\r\n    </tr>\r\n    <tr><td colspan='3' class='ms-descriptiontext'>{1}</td></tr>\r\n</table>\r\n"
		});
	}
}
