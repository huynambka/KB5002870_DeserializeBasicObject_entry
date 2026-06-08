using System;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Web.UI.MobileControls;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.MobileControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[Obsolete("The System.Web.Mobile.dll assembly has been deprecated and should no longer be used. For information about how to develop ASP.NET mobile applications, see http://go.microsoft.com/fwlink/?LinkId=157231.")]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class SPMobileSelectPersonButton : SPMobileSelectStandardFormButton
{
	private SPMobilePeopleSearchResultPane m_searchResultPane;

	internal string SearchResultListId => "__Mobile_PeopleSearchOutput";

	internal SPMobilePeopleSearchResultPane SearchResultPane
	{
		get
		{
			if (m_searchResultPane == null && !string.IsNullOrEmpty(SearchResultListId))
			{
				Control control = SPMobileUtility.FindControl(SearchResultListId, base.Form);
				if (control != null)
				{
					m_searchResultPane = control as SPMobilePeopleSearchResultPane;
				}
			}
			return m_searchResultPane;
		}
	}

	protected override void OnClick(object sender, EventArgs e)
	{
		if (TrySaveSelectedUserAsHiddenVariable())
		{
			base.OnClick(sender, e);
		}
		SearchResultPane.ResultMessageLabel.Text = SPResource.GetString("MobileNoPeopleToSaveMessage");
	}

	private bool TrySaveSelectedUserAsHiddenVariable()
	{
		if (SearchResultPane != null)
		{
			MobileListItem selection = SearchResultPane.SearchResultList.Selection;
			if (selection != null)
			{
				string value = selection.Value + ";#" + selection.Text;
				string key = "PickedUpUserValue";
				base.MobilePage.HiddenVariables[key] = value;
				return true;
			}
		}
		return false;
	}
}
