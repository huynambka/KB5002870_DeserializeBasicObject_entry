using System.Globalization;
using System.Security.Principal;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.AdministrationOperation;

namespace Microsoft.SharePoint.Upgrade;

[TargetSchemaVersion("4.0.12.0", FromBuild = "12.0.0.4518", ToBuild = "15.0.0.0")]
internal class EnsureApplicationPoolCanReadPerformanceCounter : SPWebConfigIisSiteAction
{
	public override string Description => "Add the application pool account to Performance Monitor Users group";

	public override void Upgrade()
	{
		SPApplicationPool applicationPool = base.WebApplication.ApplicationPool;
		if (applicationPool != null && !applicationPool.CanMonitorPerformanceCounters)
		{
			base.Log.DebugTag(2467203u, string.Format(CultureInfo.InvariantCulture, "Ensure the account of '{0}' can monitor performance counter", new object[1] { applicationPool.Name }));
			if (SPAdministrationServiceUtilities.IsCurrentUserMachineAdmin())
			{
				applicationPool.AddToBuiltInGroup(WellKnownSidType.BuiltinPerformanceMonitoringUsersSid);
				return;
			}
			SPAdministrationOperation administrationOperation = SPAdministrationOperationClient.AdministrationOperation;
			administrationOperation.DoAddToPerfMonUserGroup(applicationPool.Username);
		}
	}
}
