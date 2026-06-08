using System;
using System.Collections.Generic;
using System.Security.Permissions;
using System.Text;
using System.Web;
using System.Web.UI;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.MobileControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[Obsolete("The System.Web.Mobile.dll assembly has been deprecated and should no longer be used. For information about how to develop ASP.NET mobile applications, see http://go.microsoft.com/fwlink/?LinkId=157231.")]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class SPMobilePeopleSearchButton : SPMobileButtonNavigation
{
	private int m_defaultSearchLimit = 50;

	private SPMobilePeopleSearchInputPane m_searchInputPane;

	private SPMobilePeopleSearchResultPane m_searchResultPane;

	private SPPrincipalSource m_principalSource;

	protected override bool DisplayNavigation => Web.DoesUserHavePermissions(SPBasePermissions.BrowseUserInfo);

	internal string InputPaneId => "__Mobile_PeopleSearchInput";

	internal string ResultPaneId => "__Mobile_PeopleSearchOutput";

	internal SPMobilePeopleSearchInputPane SearchInputPane
	{
		get
		{
			if (m_searchInputPane == null)
			{
				Control control = SPMobileUtility.FindControl(InputPaneId, base.Form);
				if (control != null)
				{
					m_searchInputPane = control as SPMobilePeopleSearchInputPane;
				}
				else
				{
					ULS.SendTraceTag(926430055u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "SPMobilePeopleSearchButton: {0} does not contain {1}.", base.Form, typeof(SPMobilePeopleSearchInputPane));
				}
			}
			return m_searchInputPane;
		}
	}

	internal SPMobilePeopleSearchResultPane SearchResultPane
	{
		get
		{
			if (m_searchResultPane == null)
			{
				Control control = SPMobileUtility.FindControl(ResultPaneId, base.Form);
				if (control != null)
				{
					m_searchResultPane = control as SPMobilePeopleSearchResultPane;
				}
				else
				{
					ULS.SendTraceTag(926430056u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "SPMobilePeopleSearchButton: {0} does not contain {1}.", base.Form, typeof(SPMobilePeopleSearchResultPane));
				}
			}
			return m_searchResultPane;
		}
	}

	private int SearchLimit
	{
		get
		{
			string key = "mobile_peoplesearchresultlimit";
			int mobileConfigValueAsInt = SPMobileUtility.GetMobileConfigValueAsInt(Web, key);
			if (mobileConfigValueAsInt == 0)
			{
				return m_defaultSearchLimit;
			}
			return mobileConfigValueAsInt;
		}
	}

	private SPPrincipalType PrincipalType
	{
		get
		{
			if (!(base.Form is SPMobilePeoplePickerForm sPMobilePeoplePickerForm))
			{
				return SPPrincipalType.None;
			}
			if (sPMobilePeoplePickerForm.PeopleOnly)
			{
				return SPPrincipalType.User;
			}
			int selectionGroup = sPMobilePeoplePickerForm.SelectionGroup;
			if (selectionGroup <= 0)
			{
				return SPPrincipalType.User | SPPrincipalType.SecurityGroup | SPPrincipalType.SharePointGroup;
			}
			return SPPrincipalType.User | SPPrincipalType.SecurityGroup;
		}
	}

	private SPPrincipalSource PrincipalSource
	{
		get
		{
			if (m_principalSource == SPPrincipalSource.None)
			{
				if (Web.IsADAccountCreationMode)
				{
					m_principalSource = SPPrincipalSource.UserInfoList;
				}
				else
				{
					m_principalSource = SPPrincipalSource.All;
				}
			}
			return m_principalSource;
		}
	}

	private SPUserCollection UsersContainer
	{
		get
		{
			if (!(base.Form is SPMobilePeoplePickerForm { SelectionGroup: var selectionGroup }))
			{
				return null;
			}
			if (0 >= selectionGroup)
			{
				return null;
			}
			return Web.SiteGroups.GetByID(selectionGroup)?.Users;
		}
	}

	protected override void OnClick(object sender, EventArgs e)
	{
		if (SearchInputPane == null || SearchResultPane == null)
		{
			ULS.SendTraceTag(926430057u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "SPMobilePeopleSearchButton: {0} has to contain both {1} and {2}.", base.Form, typeof(SPMobilePeopleSearchInputPane), typeof(SPMobilePeopleSearchResultPane));
			return;
		}
		bool flag = false;
		string text = SearchInputPane.SearchInputTextBox.Text;
		bool reachMaxCount = false;
		IList<SPPrincipalInfo> list = SearchPeople(text, out reachMaxCount);
		if (list == null || list.Count == 0)
		{
			SearchResultPane.ResultMessageLabel.Text = SPResource.GetString("MobilePeopleNotFoundMessage");
		}
		else if (reachMaxCount)
		{
			SearchResultPane.ResultMessageLabel.Text = SPResource.GetString("MobilePeopleTooManyPeopleMessage");
		}
		else
		{
			SavePeopleSearchResultIntoHiddenField(list);
			SearchResultPane.CreatePeopleSearchResultList();
			flag = true;
		}
		SearchResultPane.ResultMessageLabel.Visible = !flag;
		SearchResultPane.SearchResultList.Visible = flag;
	}

	private void SavePeopleSearchResultIntoHiddenField(IList<SPPrincipalInfo> people)
	{
		if (people == null)
		{
			throw new ArgumentNullException("people");
		}
		StringBuilder stringBuilder = new StringBuilder();
		foreach (SPPrincipalInfo person in people)
		{
			if (person != null)
			{
				stringBuilder.Append(",#");
				stringBuilder.Append(person.PrincipalId);
				stringBuilder.Append(";#");
				stringBuilder.Append(person.DisplayName);
			}
		}
		string key = "PeopleSearchResult";
		base.MobilePage.HiddenVariables[key] = stringBuilder.ToString();
	}

	private IList<SPPrincipalInfo> SearchPeople(string search, out bool reachMaxCount)
	{
		if (string.IsNullOrEmpty(search))
		{
			reachMaxCount = false;
			return null;
		}
		return SPUtility.SearchPrincipals(Web, search, PrincipalType, PrincipalSource, UsersContainer, SearchLimit, out reachMaxCount);
	}
}
