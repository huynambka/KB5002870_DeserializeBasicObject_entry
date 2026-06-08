using System;
using System.Collections.Generic;
using System.Globalization;
using System.Security.Permissions;
using System.Text;
using System.Web;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Administration.AccessControl;
using Microsoft.SharePoint.Administration.Claims;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.WebControls
{
	// Token: 0x02002267 RID: 8807
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	public class AclEditor : UserControl
	{
		// Token: 0x17006686 RID: 26246
		// (get) Token: 0x0601594F RID: 88399 RVA: 0x00847B5B File Offset: 0x00845D5B
		// (set) Token: 0x06015950 RID: 88400 RVA: 0x00847B68 File Offset: 0x00845D68
		public SPObjectSecurity ObjectSecurity
		{
			get
			{
				return this.m_ObjectSecurity as SPObjectSecurity;
			}
			set
			{
				this.m_ObjectSecurity = value;
			}
		}

		// Token: 0x17006687 RID: 26247
		// (get) Token: 0x06015951 RID: 88401 RVA: 0x00847B71 File Offset: 0x00845D71
		public PeopleEditor PeoplePicker
		{
			get
			{
				return this.PickerAddUser;
			}
		}

		// Token: 0x17006688 RID: 26248
		// (get) Token: 0x06015952 RID: 88402 RVA: 0x00847B79 File Offset: 0x00845D79
		// (set) Token: 0x06015953 RID: 88403 RVA: 0x00847B81 File Offset: 0x00845D81
		public string AddLabel
		{
			get
			{
				return this.m_AddLabel;
			}
			set
			{
				this.m_AddLabel = value;
			}
		}

		// Token: 0x17006689 RID: 26249
		// (get) Token: 0x06015954 RID: 88404 RVA: 0x00847B8A File Offset: 0x00845D8A
		// (set) Token: 0x06015955 RID: 88405 RVA: 0x00847B92 File Offset: 0x00845D92
		public string RemoveLabel
		{
			get
			{
				return this.m_RemoveLabel;
			}
			set
			{
				this.m_RemoveLabel = value;
			}
		}

		// Token: 0x06015956 RID: 88406 RVA: 0x00847B9C File Offset: 0x00845D9C
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void OnLoad(EventArgs e)
		{
			base.OnLoad(e);
			if (this.PickerAddUser != null)
			{
				this.PickerAddUser.AfterCallbackClientScript = "AclEditor_AddBtnClickCallback";
				if (this.m_ObjectSecurity.SubjectType != SPSecuritySubjectType.Unspecified)
				{
					if (this.m_ObjectSecurity.SubjectType == SPSecuritySubjectType.Windows)
					{
						this.PickerAddUser.IsClaimsDisabled = true;
						this.lblAddDesc.Text = SPHttpUtility.HtmlEncode(SPResource.GetString("ACLEditor_AddLabel_Windows", new object[0]));
						this.lblRemoveDesc.Text = SPHttpUtility.HtmlEncode(SPResource.GetString("ACLEditor_RemoveLabel_Windows", new object[0]));
					}
					else if (this.m_ObjectSecurity.SubjectType == SPSecuritySubjectType.Claims)
					{
						this.PickerAddUser.SelectionSet = "System,User,SecGroup";
						this.PickerAddUser.ForceClaims = true;
						StringBuilder stringBuilder = new StringBuilder();
						foreach (string text in SPClaimProviderManager.Local.EnabledClaimProviderNames)
						{
							stringBuilder.Append(text);
							stringBuilder.Append(',');
						}
						if (stringBuilder.Length > 0)
						{
							this.PickerAddUser.EnabledClaimProviders = stringBuilder.ToString(0, stringBuilder.Length - 1);
						}
						this.lblAddDesc.Text = SPHttpUtility.HtmlEncode(SPResource.GetString("ACLEditor_AddLabel_Claims", new object[0]));
						this.lblRemoveDesc.Text = SPHttpUtility.HtmlEncode(SPResource.GetString("ACLEditor_RemoveLabel_Claims", new object[0]));
					}
					else if (this.m_ObjectSecurity.SubjectType == SPSecuritySubjectType.SystemClaims)
					{
						this.PickerAddUser.SelectionSet = "System";
						this.PickerAddUser.ForceClaims = true;
						this.PickerAddUser.EnabledClaimProviders = SPClaimProviderNames.System;
						this.lblAddDesc.Text = SPHttpUtility.HtmlEncode(SPResource.GetString("ACLEditor_AddLabel_Claims", new object[0]));
						this.lblRemoveDesc.Text = SPHttpUtility.HtmlEncode(SPResource.GetString("ACLEditor_RemoveLabel_Claims", new object[0]));
					}
				}
				if (!string.IsNullOrEmpty(this.m_AddLabel))
				{
					this.lblAddDesc.Text = SPHttpUtility.HtmlEncode(this.m_AddLabel);
				}
				if (!string.IsNullOrEmpty(this.m_RemoveLabel))
				{
					this.lblRemoveDesc.Text = SPHttpUtility.HtmlEncode(this.m_RemoveLabel);
				}
			}
			this.btnAdd.Attributes.Add("onclick", "javascript:AclEditor_AddBtnClick(); return false;");
			this.btnRemove.Attributes.Add("onclick", "javascript:AclEditor_RemoveBtnClick(); return false;");
		}

		// Token: 0x06015957 RID: 88407 RVA: 0x00847E14 File Offset: 0x00846014
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void OnPreRender(EventArgs e)
		{
			if (this.m_ObjectSecurity != null)
			{
				INamedAccessRights[] array = (INamedAccessRights[])this.m_ObjectSecurity.NamedAccessRights;
				StringBuilder stringBuilder = new StringBuilder();
				StringBuilder stringBuilder2 = new StringBuilder();
				foreach (INamedAccessRights namedAccessRights in array)
				{
					stringBuilder.Append("\"");
					stringBuilder.Append(namedAccessRights.Name);
					stringBuilder.Append("\",");
				}
				if (stringBuilder.Length > 0)
				{
					this.m_rights = stringBuilder.ToString(0, stringBuilder.Length - 1);
				}
				this.m_subsets = this.GetRightDependencyScript(array);
				IEnumerable<IAccessRule> accessRules = this.m_ObjectSecurity.GetAccessRules();
				StringBuilder stringBuilder3 = new StringBuilder();
				stringBuilder3.Append("<select name=\"optionBoxUsers\" id=\"optionBoxUsers\" onchange=\"javascript:AclEditor_OnUserChange();\" style=\"width: 100%\" size=\"5\">");
				foreach (IAccessRule accessRule in accessRules)
				{
					string text = accessRule.DisplayName;
					if (text.StartsWith("c:"))
					{
						PickerEntity pickerEntity = new PickerEntity();
						pickerEntity.Key = accessRule.Name;
						pickerEntity = this.PeoplePicker.ValidateEntity(pickerEntity);
						if (!string.IsNullOrEmpty(pickerEntity.DisplayText))
						{
							text = pickerEntity.DisplayText;
						}
					}
					stringBuilder3.Append("<option value =\"");
					stringBuilder3.Append(accessRule.Name);
					stringBuilder3.Append("\">");
					stringBuilder3.Append(text);
					stringBuilder3.Append("</option>");
					stringBuilder2.Append('[');
					StringBuilder stringBuilder4 = new StringBuilder();
					foreach (INamedAccessRights namedAccessRights2 in array)
					{
						stringBuilder4.Append(namedAccessRights2.AccessRights.IsSubsetOf(accessRule.AllowedRights).ToString().ToLower(CultureInfo.InvariantCulture));
						stringBuilder4.Append(',');
					}
					if (stringBuilder4.Length > 0)
					{
						stringBuilder2.Append(stringBuilder4.ToString(0, stringBuilder4.Length - 1));
					}
					stringBuilder2.Append("],");
				}
				stringBuilder3.Append("</select>");
				this.optionBoxUsers = stringBuilder3.ToString();
				if (stringBuilder2.Length > 0)
				{
					this.m_rules = stringBuilder2.ToString(0, stringBuilder2.Length - 1);
				}
				if (CultureInfo.CurrentCulture.TextInfo.IsRightToLeft)
				{
					this.rtlMode = "RTL";
					this.removeButtonFloatDirection = "left";
					return;
				}
				this.rtlMode = "LTR";
				this.removeButtonFloatDirection = "right";
			}
		}

		// Token: 0x06015958 RID: 88408 RVA: 0x008480BC File Offset: 0x008462BC
		private string GetRightDependencyScript(INamedAccessRights[] rights)
		{
			StringBuilder stringBuilder = new StringBuilder();
			for (int i = 0; i < rights.Length; i++)
			{
				stringBuilder.Append("[");
				for (int j = 0; j < rights.Length; j++)
				{
					stringBuilder.Append(rights[j].AccessRights.IsSubsetOf(rights[i].AccessRights).ToString().ToLower(CultureInfo.InvariantCulture));
					stringBuilder.Append(",");
				}
				stringBuilder.Remove(stringBuilder.Length - 1, 1);
				stringBuilder.Append("],");
			}
			return stringBuilder.ToString(0, stringBuilder.Length - 1);
		}

		// Token: 0x06015959 RID: 88409 RVA: 0x0084815C File Offset: 0x0084635C
		public void Update()
		{
			if (this.m_ObjectSecurity == null)
			{
				return;
			}
			this.m_ObjectSecurity.PurgeAccessRules();
			char[] array = new char[] { ',' };
			char[] array2 = new char[] { '|' };
			char[] array3 = new char[] { ',' };
			string value = this.HiddenRules.Value;
			string value2 = this.HiddenUsers.Value;
			string[] array4 = value.Split(array2);
			string[] array5 = value2.Split(array);
			for (int i = 0; i < array4.Length; i++)
			{
				string text = array4[i];
				if (!string.IsNullOrEmpty(text))
				{
					IAccessRights accessRights = null;
					string[] array6 = text.Split(array3);
					int num = 0;
					foreach (INamedAccessRights namedAccessRights in this.m_ObjectSecurity.NamedAccessRights)
					{
						if (string.Equals(array6[num], "true"))
						{
							if (accessRights == null)
							{
								accessRights = namedAccessRights.AccessRights;
							}
							else
							{
								accessRights = accessRights.Union(namedAccessRights.AccessRights);
							}
						}
						num++;
					}
					if (accessRights != null)
					{
						try
						{
							this.m_ObjectSecurity.AddAccessRule(this.m_ObjectSecurity.AccessRuleFactory(array5[i], accessRights));
						}
						catch (NotSupportedException)
						{
							ULS.SendTraceTag(24756289U, ULSCat.msoulscat_WSS_WebControls, ULSTraceLevel.High, "AclEditor.Update exception: User {0} cannot be found", new object[] { array5[i] });
						}
					}
				}
			}
		}

		// Token: 0x0400DF0C RID: 57100
		protected Button btnAdd;

		// Token: 0x0400DF0D RID: 57101
		protected Button btnRemove;

		// Token: 0x0400DF0E RID: 57102
		protected Label lblAddDesc;

		// Token: 0x0400DF0F RID: 57103
		protected Label lblRemoveDesc;

		// Token: 0x0400DF10 RID: 57104
		protected Label lblSelectedUser;

		// Token: 0x0400DF11 RID: 57105
		protected string m_rights = "";

		// Token: 0x0400DF12 RID: 57106
		protected string m_rules = "";

		// Token: 0x0400DF13 RID: 57107
		protected string m_subsets = "";

		// Token: 0x0400DF14 RID: 57108
		protected string optionBoxUsers = "";

		// Token: 0x0400DF15 RID: 57109
		protected string rtlMode = "";

		// Token: 0x0400DF16 RID: 57110
		protected string removeButtonFloatDirection = "";

		// Token: 0x0400DF17 RID: 57111
		protected PeopleEditor PickerAddUser;

		// Token: 0x0400DF18 RID: 57112
		protected HtmlInputHidden HiddenUsers;

		// Token: 0x0400DF19 RID: 57113
		protected HtmlInputHidden HiddenUserDisplayNames;

		// Token: 0x0400DF1A RID: 57114
		protected HtmlInputHidden HiddenRules;

		// Token: 0x0400DF1B RID: 57115
		private IObjectSecurity m_ObjectSecurity;

		// Token: 0x0400DF1C RID: 57116
		private string m_AddLabel;

		// Token: 0x0400DF1D RID: 57117
		private string m_RemoveLabel;
	}
}
