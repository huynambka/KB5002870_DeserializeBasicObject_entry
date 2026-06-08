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

namespace Microsoft.SharePoint.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class AclEditor : UserControl
{
	protected Button btnAdd;

	protected Button btnRemove;

	protected Label lblAddDesc;

	protected Label lblRemoveDesc;

	protected Label lblSelectedUser;

	protected string m_rights = "";

	protected string m_rules = "";

	protected string m_subsets = "";

	protected string optionBoxUsers = "";

	protected string rtlMode = "";

	protected string removeButtonFloatDirection = "";

	protected PeopleEditor PickerAddUser;

	protected HtmlInputHidden HiddenUsers;

	protected HtmlInputHidden HiddenUserDisplayNames;

	protected HtmlInputHidden HiddenRules;

	private IObjectSecurity m_ObjectSecurity;

	private string m_AddLabel;

	private string m_RemoveLabel;

	public SPObjectSecurity ObjectSecurity
	{
		get
		{
			return m_ObjectSecurity as SPObjectSecurity;
		}
		set
		{
			m_ObjectSecurity = value;
		}
	}

	public PeopleEditor PeoplePicker => PickerAddUser;

	public string AddLabel
	{
		get
		{
			return m_AddLabel;
		}
		set
		{
			m_AddLabel = value;
		}
	}

	public string RemoveLabel
	{
		get
		{
			return m_RemoveLabel;
		}
		set
		{
			m_RemoveLabel = value;
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnLoad(EventArgs e)
	{
		base.OnLoad(e);
		if (PickerAddUser != null)
		{
			PickerAddUser.AfterCallbackClientScript = "AclEditor_AddBtnClickCallback";
			if (m_ObjectSecurity.SubjectType != SPSecuritySubjectType.Unspecified)
			{
				if (m_ObjectSecurity.SubjectType == SPSecuritySubjectType.Windows)
				{
					PickerAddUser.IsClaimsDisabled = true;
					lblAddDesc.Text = SPHttpUtility.HtmlEncode(SPResource.GetString("ACLEditor_AddLabel_Windows"));
					lblRemoveDesc.Text = SPHttpUtility.HtmlEncode(SPResource.GetString("ACLEditor_RemoveLabel_Windows"));
				}
				else if (m_ObjectSecurity.SubjectType == SPSecuritySubjectType.Claims)
				{
					PickerAddUser.SelectionSet = "System,User,SecGroup";
					PickerAddUser.ForceClaims = true;
					StringBuilder stringBuilder = new StringBuilder();
					foreach (string enabledClaimProviderName in SPClaimProviderManager.Local.EnabledClaimProviderNames)
					{
						stringBuilder.Append(enabledClaimProviderName);
						stringBuilder.Append(',');
					}
					if (stringBuilder.Length > 0)
					{
						PickerAddUser.EnabledClaimProviders = stringBuilder.ToString(0, stringBuilder.Length - 1);
					}
					lblAddDesc.Text = SPHttpUtility.HtmlEncode(SPResource.GetString("ACLEditor_AddLabel_Claims"));
					lblRemoveDesc.Text = SPHttpUtility.HtmlEncode(SPResource.GetString("ACLEditor_RemoveLabel_Claims"));
				}
				else if (m_ObjectSecurity.SubjectType == SPSecuritySubjectType.SystemClaims)
				{
					PickerAddUser.SelectionSet = "System";
					PickerAddUser.ForceClaims = true;
					PickerAddUser.EnabledClaimProviders = SPClaimProviderNames.System;
					lblAddDesc.Text = SPHttpUtility.HtmlEncode(SPResource.GetString("ACLEditor_AddLabel_Claims"));
					lblRemoveDesc.Text = SPHttpUtility.HtmlEncode(SPResource.GetString("ACLEditor_RemoveLabel_Claims"));
				}
			}
			if (!string.IsNullOrEmpty(m_AddLabel))
			{
				lblAddDesc.Text = SPHttpUtility.HtmlEncode(m_AddLabel);
			}
			if (!string.IsNullOrEmpty(m_RemoveLabel))
			{
				lblRemoveDesc.Text = SPHttpUtility.HtmlEncode(m_RemoveLabel);
			}
		}
		btnAdd.Attributes.Add("onclick", "javascript:AclEditor_AddBtnClick(); return false;");
		btnRemove.Attributes.Add("onclick", "javascript:AclEditor_RemoveBtnClick(); return false;");
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnPreRender(EventArgs e)
	{
		if (m_ObjectSecurity == null)
		{
			return;
		}
		INamedAccessRights[] array = (INamedAccessRights[])m_ObjectSecurity.NamedAccessRights;
		StringBuilder stringBuilder = new StringBuilder();
		StringBuilder stringBuilder2 = new StringBuilder();
		INamedAccessRights[] array2 = array;
		foreach (INamedAccessRights namedAccessRights in array2)
		{
			stringBuilder.Append("\"");
			stringBuilder.Append(namedAccessRights.Name);
			stringBuilder.Append("\",");
		}
		if (stringBuilder.Length > 0)
		{
			m_rights = stringBuilder.ToString(0, stringBuilder.Length - 1);
		}
		m_subsets = GetRightDependencyScript(array);
		IEnumerable<IAccessRule> accessRules = m_ObjectSecurity.GetAccessRules();
		StringBuilder stringBuilder3 = new StringBuilder();
		stringBuilder3.Append("<select name=\"optionBoxUsers\" id=\"optionBoxUsers\" onchange=\"javascript:AclEditor_OnUserChange();\" style=\"width: 100%\" size=\"5\">");
		foreach (IAccessRule item in accessRules)
		{
			string text = item.DisplayName;
			if (text.StartsWith("c:"))
			{
				PickerEntity pickerEntity = new PickerEntity();
				pickerEntity.Key = item.Name;
				pickerEntity = PeoplePicker.ValidateEntity(pickerEntity);
				if (!string.IsNullOrEmpty(pickerEntity.DisplayText))
				{
					text = pickerEntity.DisplayText;
				}
			}
			stringBuilder3.Append("<option value =\"");
			stringBuilder3.Append(item.Name);
			stringBuilder3.Append("\">");
			stringBuilder3.Append(text);
			stringBuilder3.Append("</option>");
			stringBuilder2.Append('[');
			StringBuilder stringBuilder4 = new StringBuilder();
			INamedAccessRights[] array3 = array;
			foreach (INamedAccessRights namedAccessRights2 in array3)
			{
				stringBuilder4.Append(namedAccessRights2.AccessRights.IsSubsetOf(item.AllowedRights).ToString().ToLower(CultureInfo.InvariantCulture));
				stringBuilder4.Append(',');
			}
			if (stringBuilder4.Length > 0)
			{
				stringBuilder2.Append(stringBuilder4.ToString(0, stringBuilder4.Length - 1));
			}
			stringBuilder2.Append("],");
		}
		stringBuilder3.Append("</select>");
		optionBoxUsers = stringBuilder3.ToString();
		if (stringBuilder2.Length > 0)
		{
			m_rules = stringBuilder2.ToString(0, stringBuilder2.Length - 1);
		}
		if (CultureInfo.CurrentCulture.TextInfo.IsRightToLeft)
		{
			rtlMode = "RTL";
			removeButtonFloatDirection = "left";
		}
		else
		{
			rtlMode = "LTR";
			removeButtonFloatDirection = "right";
		}
	}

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

	public void Update()
	{
		if (m_ObjectSecurity == null)
		{
			return;
		}
		m_ObjectSecurity.PurgeAccessRules();
		char[] separator = new char[1] { ',' };
		char[] separator2 = new char[1] { '|' };
		char[] separator3 = new char[1] { ',' };
		string value = HiddenRules.Value;
		string value2 = HiddenUsers.Value;
		string[] array = value.Split(separator2);
		string[] array2 = value2.Split(separator);
		for (int i = 0; i < array.Length; i++)
		{
			string text = array[i];
			if (string.IsNullOrEmpty(text))
			{
				continue;
			}
			IAccessRights accessRights = null;
			string[] array3 = text.Split(separator3);
			int num = 0;
			foreach (INamedAccessRights namedAccessRight in m_ObjectSecurity.NamedAccessRights)
			{
				if (string.Equals(array3[num], "true"))
				{
					accessRights = ((accessRights != null) ? accessRights.Union(namedAccessRight.AccessRights) : namedAccessRight.AccessRights);
				}
				num++;
			}
			if (accessRights != null)
			{
				try
				{
					m_ObjectSecurity.AddAccessRule(m_ObjectSecurity.AccessRuleFactory(array2[i], accessRights));
				}
				catch (NotSupportedException)
				{
					ULS.SendTraceTag(24756289u, ULSCat.msoulscat_WSS_WebControls, ULSTraceLevel.High, "AclEditor.Update exception: User {0} cannot be found", array2[i]);
				}
			}
		}
	}
}
