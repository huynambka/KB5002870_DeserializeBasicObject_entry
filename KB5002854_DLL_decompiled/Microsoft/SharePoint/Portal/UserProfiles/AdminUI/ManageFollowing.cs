using System;
using System.Globalization;
using System.Security.Permissions;
using System.Web.UI;
using Microsoft.Office.Server.Administration;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Portal.WebControls;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.Portal.UserProfiles.AdminUI;

[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
public class ManageFollowing : ProfileAdminPage
{
	protected InputForm PersonalSiteForm;

	protected InputFormTextBox PeopleLimitField;

	protected InputFormRangeValidator PeopleLimitValidator;

	protected InputFormTextBox DocumentsLimitField;

	protected InputFormRangeValidator DocumentsLimitValidator;

	protected InputFormTextBox SitesLimitField;

	protected InputFormRangeValidator SitesLimitValidator;

	protected InputFormButtonAtBottom OkButton;

	protected InputFormButtonAtBottom CancelButton;

	protected override void OnInit(EventArgs e)
	{
		OkButton.Click += OnOkClick;
		CancelButton.Click += OnCancelClick;
		PeopleLimitValidator.EnableClientScript = true;
		DocumentsLimitValidator.EnableClientScript = true;
		SitesLimitValidator.EnableClientScript = true;
		base.OnInit(e);
	}

	protected override void OnLoad(EventArgs e)
	{
		if (!((Control)(object)this).Page.IsPostBack)
		{
			UserProfileApplicationProxy currentApplicationProxy = ProfileAdminPage.CurrentApplicationProxy;
			PeopleLimitField.Text = currentApplicationProxy.PeopleFollowingLimit.ToString(CultureInfo.InvariantCulture);
			DocumentsLimitField.Text = currentApplicationProxy.DocumentsFollowingLimit.ToString(CultureInfo.InvariantCulture);
			SitesLimitField.Text = currentApplicationProxy.SitesFollowingLimit.ToString(CultureInfo.InvariantCulture);
		}
		((LayoutsPageBase)this).OnLoad(e);
	}

	private void OnOkClick(object sender, EventArgs args)
	{
		if (((Page)(object)this).IsValid)
		{
			UserProfileApplicationProxy currentApplicationProxy = ProfileAdminPage.CurrentApplicationProxy;
			UserProfileApplication currentApplication = ProfileAdminPage.CurrentApplication;
			currentApplicationProxy.DemandAdministrationAccess(UserProfileApplicationAdminRights.ManageProfiles);
			SPUtility.ValidateFormDigest();
			int peopleFollowingLimit = int.Parse(PeopleLimitField.Text, CultureInfo.InvariantCulture);
			int documentsFollowingLimit = int.Parse(DocumentsLimitField.Text, CultureInfo.InvariantCulture);
			int sitesFollowingLimit = int.Parse(SitesLimitField.Text, CultureInfo.InvariantCulture);
			currentApplication.PeopleFollowingLimit = peopleFollowingLimit;
			currentApplication.DocumentsFollowingLimit = documentsFollowingLimit;
			currentApplication.SitesFollowingLimit = sitesFollowingLimit;
			((SPPersistedObject)currentApplication).Update();
			currentApplicationProxy.ClearCachedProfileProperties();
		}
		ProfileAdminPage.RedirectToManageUserProfileServiceApplicationPage(useSource: true);
	}

	private void OnCancelClick(object sender, EventArgs args)
	{
		ProfileAdminPage.RedirectToManageUserProfileServiceApplicationPage(useSource: true);
	}
}
