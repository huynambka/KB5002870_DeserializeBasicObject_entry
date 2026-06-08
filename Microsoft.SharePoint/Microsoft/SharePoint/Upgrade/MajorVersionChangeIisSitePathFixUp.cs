using System;
using System.Globalization;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.AdministrationOperation;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x020031EE RID: 12782
	[TargetSchemaVersion("4.0.1.0", FromBuild = "12.0.0.4518", ToBuild = "13.0.1616.1000")]
	internal class MajorVersionChangeIisSitePathFixUp : SPIisWebSiteWssAction
	{
		// Token: 0x17009D70 RID: 40304
		// (get) Token: 0x0601E792 RID: 124818 RVA: 0x00A7DDDC File Offset: 0x00A7BFDC
		public override string Description
		{
			get
			{
				return "Fix the virtual directories to point to the latest version setup path.";
			}
		}

		// Token: 0x0601E793 RID: 124819 RVA: 0x00A7DDE4 File Offset: 0x00A7BFE4
		public override void Upgrade()
		{
			bool flag = base.WebApplication is SPAdministrationWebApplication;
			if (Microsoft.SharePoint.Administration.SPAdministrationServiceUtilities.IsCurrentUserMachineAdmin())
			{
				Microsoft.SharePoint.Administration.SPUpgradeAssistant.MajorIisWebSiteFixUp(base.IisWebSite.InstanceId, flag);
				return;
			}
			SPAdministrationOperation administrationOperation = SPAdministrationOperationClient.AdministrationOperation;
			if (!administrationOperation.DoMajorIisWebSiteFixUp(base.IisWebSite.InstanceId, flag))
			{
				throw new SPUpgradeException(string.Format(CultureInfo.InvariantCulture, "DoMajorIisWebSiteFixUp {0} failed.", new object[] { base.IisWebSite.InstanceId }));
			}
		}
	}
}
