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

namespace Microsoft.SharePoint.Applications.GroupBoard.MobileControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[EditorBrowsable(EditorBrowsableState.Never)]
[Obsolete("The System.Web.Mobile.dll assembly has been deprecated and should no longer be used. For information about how to develop ASP.NET mobile applications, see http://go.microsoft.com/fwlink/?LinkId=157231.")]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class SPMobileGroupBoardDateTimeRefreshButton : SPMobileButtonNavigation
{
	private SPMobileGroupBoardDateTimeInput m_targetDateTimeInput;

	private SPMobileEventsViewPeoplePicker m_targetPeoplePicker;

	public string TargetDateTimeInputId { get; set; }

	public string TargetPeoplePickerId { get; set; }

	protected SPMobileGroupBoardDateTimeInput TargetDateTimeInput
	{
		get
		{
			if (m_targetDateTimeInput == null)
			{
				Control control = SPMobileUtility.FindControl(TargetDateTimeInputId, base.Form);
				if (control != null)
				{
					m_targetDateTimeInput = control as SPMobileGroupBoardDateTimeInput;
				}
			}
			return m_targetDateTimeInput;
		}
	}

	protected SPMobileEventsViewPeoplePicker TargetPeoplePicker
	{
		get
		{
			if (m_targetPeoplePicker == null)
			{
				Control control = SPMobileUtility.FindControl(TargetPeoplePickerId, base.Form);
				if (control != null)
				{
					m_targetPeoplePicker = control as SPMobileEventsViewPeoplePicker;
				}
			}
			return m_targetPeoplePicker;
		}
	}

	private object TargetDate
	{
		get
		{
			if (TargetDateTimeInput == null || !(TargetDateTimeInput.ParsedDateTime is DateTime))
			{
				return null;
			}
			return TargetDateTimeInput.ParsedDateTime;
		}
	}

	protected override bool DisplayNavigation => true;

	protected override void OnClick(object sender, EventArgs e)
	{
		if (TargetDate == null)
		{
			return;
		}
		string mobileViewPageUrl = SPMobileUtility.GetMobileViewPageUrl(List, View, Web);
		mobileViewPageUrl = GroupBoardMobileUtility.AppendDate(mobileViewPageUrl, (DateTime)TargetDate);
		if (TargetPeoplePicker != null)
		{
			string userId = string.Empty;
			MobileListItem selection = TargetPeoplePicker.PeopleList.Selection;
			if (selection != null)
			{
				userId = GroupBoardMobileUtility.ExtractUserId(selection.Value);
			}
			else if (!SPUtility.IsAnonymousAccess)
			{
				int currentUserId = GroupBoardMobileUtility.GetCurrentUserId();
				userId = Convert.ToString(currentUserId, CultureInfo.InvariantCulture);
			}
			mobileViewPageUrl = GroupBoardMobileUtility.AppendUserId(mobileViewPageUrl, userId);
		}
		if (base.MobilePage.IsValid)
		{
			SPMobileUtility.Redirect(mobileViewPageUrl, SPRedirectFlags.DoNotEncodeUrl, Context);
		}
	}
}
