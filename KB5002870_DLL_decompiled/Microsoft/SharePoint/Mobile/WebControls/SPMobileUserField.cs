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

namespace Microsoft.SharePoint.Mobile.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class SPMobileUserField : SPMobileBaseTextField
{
	private Control m_UserFieldControl;

	protected virtual SPFieldUser UserField => Field as SPFieldUser;

	protected virtual Control UserFieldControl
	{
		get
		{
			if (m_UserFieldControl == null)
			{
				if (SPMobileUtility.IsIExplorer(Context.Request.Browser))
				{
					UserField userField = new UserField();
					userField.FieldName = InternalName;
					m_UserFieldControl = userField;
					m_UserFieldControl.ID = Field.InternalName + "_UserField";
				}
				else
				{
					ClientPeoplePicker userFieldControl = new ClientPeoplePicker();
					m_UserFieldControl = userFieldControl;
					m_UserFieldControl.ID = Field.InternalName + "_PeoplePicker";
				}
			}
			return m_UserFieldControl;
		}
	}

	public override object PostValue
	{
		get
		{
			string result = "";
			ArrayList arrayList = ((!SPMobileUtility.IsIExplorer(Context.Request.Browser)) ? ((ClientPeoplePicker)UserFieldControl).ResolvedEntities : ((UserField)UserFieldControl).PeoplePicker.ResolvedEntities);
			if (arrayList.Count > 0)
			{
				SPFieldUser sPFieldUser = (SPFieldUser)Field;
				if (!sPFieldUser.AllowMultipleValues)
				{
					PickerEntity pickerEntity = (PickerEntity)arrayList[0];
					string text = pickerEntity.EntityData[PeopleEditor.PeopleInfo.SPUserId] as string;
					string text2 = pickerEntity.EntityData[PeopleEditor.PeopleInfo.SPGroupId] as string;
					result = ((!string.IsNullOrEmpty(text)) ? text : (string.IsNullOrEmpty(text2) ? ("-1;#" + pickerEntity.Key) : text2));
				}
				else
				{
					List<string> list = new List<string>();
					foreach (PickerEntity item2 in arrayList)
					{
						string item = "-1";
						string text3 = item2.EntityData[PeopleEditor.PeopleInfo.SPUserId] as string;
						string text4 = item2.EntityData[PeopleEditor.PeopleInfo.SPGroupId] as string;
						if (!string.IsNullOrEmpty(text3))
						{
							item = text3;
						}
						else if (!string.IsNullOrEmpty(text4))
						{
							item = text4;
						}
						list.Add(item);
						list.Add(item2.Key);
					}
					result = SPUtility.ConvertMultiColumnValueToString(list, bAddLeadingTailingDelimiter: false);
				}
			}
			return result;
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnInit(EventArgs e)
	{
		base.OnInit(e);
		if (PageType != PAGETYPE.PAGE_EDITFORM && PageType != PAGETYPE.PAGE_NEWFORM)
		{
			return;
		}
		if (Page is SPMobilePage sPMobilePage)
		{
			sPMobilePage.ActivateScriptOnDemandSupport();
		}
		if (!Page.IsPostBack)
		{
			return;
		}
		if (SPMobileUtility.IsIExplorer(Context.Request.Browser))
		{
			if (UserFieldControl is UserField { PeoplePicker: not null } userField)
			{
				userField.PeoplePicker.EnableBrowse = false;
				userField.PeoplePicker.ShowButtons = false;
			}
		}
		else if (UserFieldControl is ClientPeoplePicker clientPeoplePicker)
		{
			clientPeoplePicker.AllowMultipleEntities = UserField.AllowMultipleValues;
			clientPeoplePicker.PrincipalAccountType = UserField.PrincipalAccountType;
			clientPeoplePicker.Required = UserField.Required;
			clientPeoplePicker.AutoFillEnabled = false;
			clientPeoplePicker.InitialHelpText = " ";
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnPreRender(EventArgs e)
	{
		base.OnPreRender(e);
		if (PageType != PAGETYPE.PAGE_EDITFORM && PageType != PAGETYPE.PAGE_NEWFORM)
		{
			return;
		}
		if (SPMobileUtility.IsIExplorer(Context.Request.Browser))
		{
			if (UserFieldControl is UserField { PeoplePicker: not null } userField)
			{
				userField.PeoplePicker.EnableBrowse = false;
				userField.PeoplePicker.ShowButtons = false;
			}
		}
		else if (UserFieldControl is ClientPeoplePicker clientPeoplePicker)
		{
			clientPeoplePicker.AllowMultipleEntities = UserField.AllowMultipleValues;
			clientPeoplePicker.PrincipalAccountType = UserField.PrincipalAccountType;
			clientPeoplePicker.Required = UserField.Required;
			clientPeoplePicker.AutoFillEnabled = false;
			clientPeoplePicker.InitialHelpText = " ";
		}
	}

	protected override Control CreateControlForNew()
	{
		if (Field == null)
		{
			return null;
		}
		Microsoft.SharePoint.Mobile.Controls.Panel panel = new Microsoft.SharePoint.Mobile.Controls.Panel();
		panel.BreakAfter = false;
		Microsoft.SharePoint.Mobile.Controls.Panel panel2 = panel;
		panel2.Controls.Add(UserFieldControl);
		return panel2;
	}

	protected override Control CreateControlForEdit()
	{
		Control result = CreateControlForNew();
		if (Item != null && Field != null && !Page.IsPostBack)
		{
			object obj = Item[InternalName];
			if (!SPMobileUtility.IsIExplorer(Context.Request.Browser) && UserFieldControl is ClientPeoplePicker clientPeoplePicker && obj != null)
			{
				clientPeoplePicker.InitialUserAccounts = Field.GetFieldValueAsText(obj);
			}
		}
		return result;
	}

	protected override BaseValidator[] CreateValidators()
	{
		return null;
	}
}
