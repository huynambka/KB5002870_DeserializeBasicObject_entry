using System;
using System.Web.UI;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Utilities;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.Portal.UserProfiles.AdminUI;

public class ManageUserProfileServiceApplicationCentralAdmin : ManageUserProfileServiceApplicationBase
{
	protected FeatureLinkSections Sections;

	private void Page_Load(object sender, EventArgs e)
	{
		if ((SPPersistedObject)null != (SPPersistedObject)(object)ProfileAdminPage.CurrentApplication && Sections != null)
		{
			try
			{
				SPPartitionOptions partitionOptions = SPServiceApplicationUtilities.GetPartitionOptions((SPServiceApplication)(object)ProfileAdminPage.CurrentApplication);
				if (SPPartitionOptions.UniquePartitionPerSubscription == partitionOptions)
				{
					Sections.Location = "Microsoft.SharePoint.ManageUserProfileServiceApplication.ManageUserProfileServiceApplicationHoster";
				}
			}
			catch (Exception ex)
			{
				ULS.SendExceptionTag(1647601008u, ULSCat.msoulscat_SPS_UserProfiles, ex, "ManageUserProfileServiceApplication: Failed to set the correct links based on Hosting mode.");
			}
		}
		if (!((Control)(object)this).Page.IsPostBack)
		{
			SetPageStrings();
		}
		TestProxyConnection();
	}
}
