using System;
using Microsoft.Office.Server.Administration;
using Microsoft.Office.Server.UserProfiles;
using Microsoft.SharePoint.Portal.WebControls;

namespace Microsoft.SharePoint.Portal.UserProfiles.AdminUI;

public class ManagePrivacyPolicy : ProfileAdminPage
{
	protected LabelLoc lblPageDescription;

	protected LabelLoc lblPrivacySettingsOverrideDescription;

	protected override void OnLoad(EventArgs e)
	{
		if (PeopleSetup.OnlyBasicFeaturesInstalled())
		{
			lblPageDescription.Text = StringResourceManager.GetString((LocStringId)3882);
		}
		UserProfileApplicationProxy currentApplicationProxy = ProfileAdminPage.CurrentApplicationProxy;
		Guid currentPartitionId = ProfileAdminPage.CurrentPartitionId;
		if (currentApplicationProxy.GetMySitesPublicEnabled(currentPartitionId))
		{
			lblPrivacySettingsOverrideDescription.Text = "<br />" + StringResourceManager.GetString((LocStringId)8318);
		}
	}
}
