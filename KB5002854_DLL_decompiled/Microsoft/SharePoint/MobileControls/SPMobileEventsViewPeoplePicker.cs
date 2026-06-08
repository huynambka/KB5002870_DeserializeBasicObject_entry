using System;
using System.Globalization;
using System.Security.Permissions;
using System.Web;
using System.Web.UI.MobileControls;
using Microsoft.SharePoint.Applications.GroupBoard.MobileControls;
using Microsoft.SharePoint.Applications.GroupBoard.Utilities;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.MobileControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[Obsolete("The System.Web.Mobile.dll assembly has been deprecated and should no longer be used. For information about how to develop ASP.NET mobile applications, see http://go.microsoft.com/fwlink/?LinkId=157231.")]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class SPMobileEventsViewPeoplePicker : SPMobileComponent
{
	private SPMobileSelectionList m_peopleList;

	private SPMobileSelectPeoplePickerFormButton m_pickerButton;

	public override bool Visible
	{
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		get
		{
			if (List != null)
			{
				return List.EnablePeopleSelector;
			}
			return false;
		}
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		set
		{
			base.Visible = value;
		}
	}

	public SPMobileSelectionList PeopleList
	{
		get
		{
			if (m_peopleList == null)
			{
				m_peopleList = new SPMobileSelectionList
				{
					ID = ID + "__PeopleList",
					BreakAfter = false
				};
			}
			return m_peopleList;
		}
	}

	protected SPMobileSelectPeoplePickerFormButton PeoplePickerNavigationButton
	{
		get
		{
			if (m_pickerButton == null)
			{
				string text = SPResource.GetString("MobilePeoplePickerNavigationText");
				m_pickerButton = new SPMobileSelectPeoplePickerFormButton
				{
					Text = text,
					TargetControlId = PeopleList.ID,
					BreakAfter = BreakAfter
				};
			}
			return m_pickerButton;
		}
	}

	internal bool ExceedsUserNumberLimit
	{
		get
		{
			if (OptionNumberLimit == 0)
			{
				return false;
			}
			return Web.SiteUsers.Count > OptionNumberLimit;
		}
	}

	private int OptionNumberLimit => SPMobileUtility.GetMobileConfigValueAsInt(Web, "mobile_userfieldoptionnumberlimit");

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnInit(EventArgs e)
	{
		base.OnInit(e);
		CreatePeopleListControl();
		Controls.Add(new SPMobileNoBreakSpace());
		Controls.Add(PeoplePickerNavigationButton);
	}

	private void CreatePeopleListControl()
	{
		if (SPUtility.IsAnonymousAccess)
		{
			return;
		}
		int currentUserId = GroupBoardMobileUtility.GetCurrentUserId();
		if (currentUserId == -1 || ExceedsUserNumberLimit)
		{
			Controls.Add(new SPMobileGroupBoardUserLabel
			{
				BreakAfter = false
			});
			return;
		}
		foreach (SPUser siteUser in Web.SiteUsers)
		{
			if (siteUser == null || string.IsNullOrEmpty(siteUser.Name))
			{
				continue;
			}
			string name = siteUser.Name;
			string text = Convert.ToString(siteUser.ID, CultureInfo.InvariantCulture);
			if (!string.IsNullOrEmpty(text))
			{
				string value = text + ";#" + name;
				MobileListItem mobileListItem = new MobileListItem(siteUser.Name, value);
				if (!Page.IsPostBack)
				{
					mobileListItem.Selected = siteUser.ID == currentUserId;
				}
				PeopleList.Items.Add(mobileListItem);
			}
		}
		Controls.Add(PeopleList);
	}
}
