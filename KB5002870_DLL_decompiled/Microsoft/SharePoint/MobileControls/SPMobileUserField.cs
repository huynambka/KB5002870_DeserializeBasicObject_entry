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

namespace Microsoft.SharePoint.MobileControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[Obsolete("The System.Web.Mobile.dll assembly has been deprecated and should no longer be used. For information about how to develop ASP.NET mobile applications, see http://go.microsoft.com/fwlink/?LinkId=157231.")]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class SPMobileUserField : SPMobileLookupField
{
	private Dictionary<int, string> m_entityDictionary;

	private SPMobileSelectPeoplePickerFormButton m_pickerFormNavigationButton;

	protected override string OptionNumberLimitKey => "mobile_userfieldoptionnumberlimit";

	protected override string OptionTextLengthLimitKey => "mobile_userfieldoptiontextlimit";

	protected override string DisplaySelectionNumberLimitKey => "mobile_multiuser_displaylimitforselectedusers";

	protected virtual SPFieldUser UserField => Field as SPFieldUser;

	public override int OptionCount => EntityDictionary.Count;

	internal Dictionary<int, string> EntityDictionary
	{
		get
		{
			if (m_entityDictionary == null)
			{
				m_entityDictionary = new Dictionary<int, string>();
				foreach (object item in QueryEntities())
				{
					int num = 0;
					string value = null;
					if (item is SPUser sPUser)
					{
						if (!sPUser.LoginName.Equals("SHAREPOINT\\system"))
						{
							num = sPUser.ID;
							value = sPUser.Name;
						}
					}
					else if (item is SPGroup sPGroup)
					{
						num = sPGroup.ID;
						value = sPGroup.Name;
					}
					if (num != 0)
					{
						m_entityDictionary.Add(num, value);
					}
				}
			}
			return m_entityDictionary;
		}
	}

	protected SPMobileSelectPeoplePickerFormButton PickerFormNavigationButton
	{
		get
		{
			if (m_pickerFormNavigationButton == null)
			{
				string text = SPResource.GetString("MobilePeoplePickerNavigationText");
				m_pickerFormNavigationButton = new SPMobileSelectPeoplePickerFormButton();
				m_pickerFormNavigationButton.Text = text;
				m_pickerFormNavigationButton.BreakAfter = false;
				if (UserField != null)
				{
					m_pickerFormNavigationButton.TargetControlId = (ReadOnly ? LabelControl.ID : SelectionListControl.ID);
					m_pickerFormNavigationButton.IsPeopleOnly = UserField.SelectionMode == SPFieldUserSelectionMode.PeopleOnly;
					m_pickerFormNavigationButton.SelectionGroup = UserField.SelectionGroup;
				}
			}
			return m_pickerFormNavigationButton;
		}
	}

	protected override SPField LookupField
	{
		get
		{
			if (List.DoesUserHavePermissionsForUI(SPBasePermissions.BrowseUserInfo))
			{
				return base.LookupField;
			}
			return null;
		}
	}

	protected override MobileControl CreateControlForNew()
	{
		MobileControl mobileControl = base.CreateControlForNew();
		if (ReadOnly)
		{
			return mobileControl;
		}
		Panel panel = new Panel();
		panel.BreakAfter = false;
		Panel panel2 = panel;
		mobileControl.BreakAfter = false;
		panel2.Controls.Add(mobileControl);
		if (!UserField.AllowMultipleValues)
		{
			panel2.Controls.Add(new SPMobileNoBreakSpace());
			panel2.Controls.Add(PickerFormNavigationButton);
		}
		return panel2;
	}

	protected override MobileControl CreateChoiceControl()
	{
		SelectionListControl.Items.Clear();
		if (!base.Required)
		{
			SelectionListControl.Items.Add(base.NoneOption);
		}
		int num = 0;
		foreach (int key in EntityDictionary.Keys)
		{
			if (base.OptionNumberLimit > 0 && num++ >= base.OptionNumberLimit)
			{
				break;
			}
			string text = EntityDictionary[key];
			string ellipsisString = SPMobileUtility.GetEllipsisString(text, base.OptionTextLengthLimit);
			string text2 = Convert.ToString(key, CultureInfo.InvariantCulture);
			if (!string.IsNullOrEmpty(ellipsisString) && !string.IsNullOrEmpty(text2))
			{
				string value = text2 + ";#" + text;
				MobileListItem mobileListItem = new MobileListItem(ellipsisString, value);
				if (!Page.IsPostBack)
				{
					mobileListItem.Selected = key.Equals(LookupId);
				}
				SelectionListControl.Items.Add(mobileListItem);
			}
		}
		InsertPickedUpUser();
		return SelectionListControl;
	}

	private void InsertPickedUpUser()
	{
		string text = base.MobilePage.HiddenVariables[SelectionListControl.ID] as string;
		if (!string.IsNullOrEmpty(text))
		{
			SPMobileUtility.InsertAsFirstUserItem(SelectionListControl, text, base.OptionTextLengthLimit);
		}
		else if (ItemFieldValue != null)
		{
			string source = Convert.ToString(ItemFieldValue, CultureInfo.InvariantCulture);
			int num = GroupBoardMobileUtility.ExtractUserIdAsInt(source);
			if (num > 0)
			{
				string text2 = EntityDictionary[num];
				string text3 = Convert.ToString(num, CultureInfo.InvariantCulture);
				string itemValue = text3 + ";#" + text2;
				SPMobileUtility.InsertAsFirstListItem(SelectionListControl, text2, itemValue, base.OptionTextLengthLimit);
			}
		}
	}

	protected virtual IList QueryEntities()
	{
		ArrayList arrayList = new ArrayList();
		SPGroup sPGroup = null;
		SPGroupCollection sPGroupCollection = null;
		SPUserCollection sPUserCollection = null;
		if (UserField.SelectionGroup > 0)
		{
			try
			{
				sPGroup = Web.SiteGroups.GetByID(UserField.SelectionGroup);
				sPUserCollection = sPGroup.Users;
			}
			catch (ArgumentException)
			{
			}
		}
		else
		{
			sPGroupCollection = Web.SiteGroups;
			sPUserCollection = Web.SiteUsers;
		}
		if (UserField.SelectionMode == SPFieldUserSelectionMode.PeopleAndGroups)
		{
			if (sPGroup != null)
			{
				arrayList.Add(sPGroup);
			}
			else if (sPGroupCollection != null)
			{
				arrayList.AddRange(sPGroupCollection);
			}
		}
		if (sPUserCollection != null)
		{
			arrayList.AddRange(sPUserCollection);
		}
		return arrayList;
	}
}
