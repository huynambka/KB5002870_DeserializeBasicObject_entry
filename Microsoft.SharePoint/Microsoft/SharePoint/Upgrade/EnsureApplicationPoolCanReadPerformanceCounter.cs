using System;
using System.Globalization;
using System.Security.Principal;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.AdministrationOperation;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x020031FB RID: 12795
	[TargetSchemaVersion("4.0.12.0", FromBuild = "12.0.0.4518", ToBuild = "15.0.0.0")]
	internal class EnsureApplicationPoolCanReadPerformanceCounter : SPWebConfigIisSiteAction
	{
		// Token: 0x17009D84 RID: 40324
		// (get) Token: 0x0601E7E0 RID: 124896 RVA: 0x00A80CC4 File Offset: 0x00A7EEC4
		public override string Description
		{
			get
			{
				return "Add the application pool account to Performance Monitor Users group";
			}
		}

		// Token: 0x0601E7E1 RID: 124897 RVA: 0x00A80CCC File Offset: 0x00A7EECC
		public override void Upgrade()
		{
			SPApplicationPool applicationPool = base.WebApplication.ApplicationPool;
			if (applicationPool != null && !applicationPool.CanMonitorPerformanceCounters)
			{
				base.Log.DebugTag(2467203U, string.Format(CultureInfo.InvariantCulture, "Ensure the account of '{0}' can monitor performance counter", new object[] { applicationPool.Name }));
				if (Microsoft.SharePoint.Administration.SPAdministrationServiceUtilities.IsCurrentUserMachineAdmin())
				{
					applicationPool.AddToBuiltInGroup(WellKnownSidType.BuiltinPerformanceMonitoringUsersSid);
					return;
				}
				SPAdministrationOperation administrationOperation = SPAdministrationOperationClient.AdministrationOperation;
				administrationOperation.DoAddToPerfMonUserGroup(applicationPool.Username);
			}
		}
	}
}
