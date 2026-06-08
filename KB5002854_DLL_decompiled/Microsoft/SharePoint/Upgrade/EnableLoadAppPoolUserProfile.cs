using System.Globalization;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.AdministrationOperation;

namespace Microsoft.SharePoint.Upgrade;

[TargetSchemaVersion("4.0.27.0", FromBuild = "12.0.0.4518", ToBuild = "14.0.4730.1000")]
internal class EnableLoadAppPoolUserProfile : SPIisWebSiteWssAction
{
	public override string Description => "Enable the app pool setting to load user profile.";

	public override void Upgrade()
	{
		SPApplicationPool applicationPool = base.WebApplication.ApplicationPool;
		if (SPAdministrationServiceUtilities.IsCurrentUserMachineAdmin())
		{
			SPIisApplicationPool.EnableLoadUserProfile(applicationPool.Name);
			return;
		}
		SPAdministrationOperation administrationOperation = SPAdministrationOperationClient.AdministrationOperation;
		if (!administrationOperation.DoEnsureLoadAppPoolUserProfile(applicationPool.Name))
		{
			base.Log.ErrorTag(2467229u, string.Format(CultureInfo.InvariantCulture, "An error occured while enabling the setting to load user profile for the application pool: {0}", new object[1] { applicationPool.Name }));
		}
	}
}
