using System;
using System.Globalization;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.AdministrationOperation;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x0200320A RID: 12810
	[TargetSchemaVersion("4.0.27.0", FromBuild = "12.0.0.4518", ToBuild = "14.0.4730.1000")]
	internal class EnableLoadAppPoolUserProfile : SPIisWebSiteWssAction
	{
		// Token: 0x17009D93 RID: 40339
		// (get) Token: 0x0601E815 RID: 124949 RVA: 0x00A81BD2 File Offset: 0x00A7FDD2
		public override string Description
		{
			get
			{
				return "Enable the app pool setting to load user profile.";
			}
		}

		// Token: 0x0601E816 RID: 124950 RVA: 0x00A81BDC File Offset: 0x00A7FDDC
		public override void Upgrade()
		{
			SPApplicationPool applicationPool = base.WebApplication.ApplicationPool;
			if (Microsoft.SharePoint.Administration.SPAdministrationServiceUtilities.IsCurrentUserMachineAdmin())
			{
				Microsoft.SharePoint.Administration.SPIisApplicationPool.EnableLoadUserProfile(applicationPool.Name);
				return;
			}
			SPAdministrationOperation administrationOperation = SPAdministrationOperationClient.AdministrationOperation;
			if (!administrationOperation.DoEnsureLoadAppPoolUserProfile(applicationPool.Name))
			{
				base.Log.ErrorTag(2467229U, string.Format(CultureInfo.InvariantCulture, "An error occured while enabling the setting to load user profile for the application pool: {0}", new object[] { applicationPool.Name }));
			}
		}
	}
}
