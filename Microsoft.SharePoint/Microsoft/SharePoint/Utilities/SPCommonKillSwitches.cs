using System;
using Microsoft.SharePoint.Internal;

namespace Microsoft.SharePoint.Utilities
{
	// Token: 0x02002170 RID: 8560
	internal static class SPCommonKillSwitches
	{
		// Token: 0x06014F50 RID: 85840 RVA: 0x00815B48 File Offset: 0x00813D48
		public static bool IsStorageTracesKillSwitchActivated()
		{
			Guid guid = new Guid("76d9d353-2da7-4039-92b9-e6a9ac13b0cb");
			return SPKillSwitch.IsActivated(guid, "05/24/2017", "StorageTracesKillSwitch");
		}

		// Token: 0x06014F51 RID: 85841 RVA: 0x00815B71 File Offset: 0x00813D71
		public static bool IsOpenWebWithRelativeUrlKillSwitchActivated()
		{
			return SPKillSwitch.IsActivated(SPCommonKillSwitches.openWebWithRelativeUrlKillSwitch, "7/5/2017", "Open Web with Relative Url during EnsureSiteFeatureUpgraded.");
		}

		// Token: 0x06014F52 RID: 85842 RVA: 0x00815B88 File Offset: 0x00813D88
		public static bool RemoveStorageLockKillSwitchActivated()
		{
			Guid guid = new Guid("190f0547-6b60-4d59-b902-547f8300d0ae");
			return SPKillSwitch.IsActivated(guid, "07/10/2017", "StorageLockKillSwitch");
		}

		// Token: 0x06014F53 RID: 85843 RVA: 0x00815BB4 File Offset: 0x00813DB4
		public static bool CheckStorageQuotaCorrectnessKillSwitchActivated()
		{
			Guid guid = new Guid("58b3468d-3db0-486d-9dc1-65574e16cc38");
			return SPKillSwitch.IsActivated(guid, "07/10/2017", "CheckStorageQuotaCorrectnessKillSwitch");
		}

		// Token: 0x06014F54 RID: 85844 RVA: 0x00815BDD File Offset: 0x00813DDD
		public static bool IsRegisterOriginalSiteIdKillSwitchActivated()
		{
			return SPKillSwitch.IsActivated(SPCommonKillSwitches.registerOriginalSiteIdKillSwitch, "8/12/2017", "registerOriginalSiteId to moved site table once a redirection site created during cross geo site move.");
		}

		// Token: 0x06014F55 RID: 85845 RVA: 0x00815BF3 File Offset: 0x00813DF3
		public static bool IsImmediateForceDeleteEnabled()
		{
			return SPKillSwitch.IsActivated(SPCommonKillSwitches.immediateForceDeleteEnabledKillSwitch, "8/16/2017", "immediateForceDeleteEnabledKillSwitch to force delete a site immedidately when restore failed.");
		}

		// Token: 0x06014F56 RID: 85846 RVA: 0x00815C09 File Offset: 0x00813E09
		public static bool IsAddMovedSitesLogKillSwitchEnabled()
		{
			return SPKillSwitch.IsActivated(SPCommonKillSwitches.addMovedSitesLogKillSwitch, "8/21/2017", "add logs for moved site for troubleshooting.");
		}

		// Token: 0x06014F57 RID: 85847 RVA: 0x00815C1F File Offset: 0x00813E1F
		public static bool IsSpecifyContentDBDuringRestoreKillSwitchActivated()
		{
			return SPKillSwitch.IsActivated(SPCommonKillSwitches.specifyContentDBDuringRestoreKillSwitch, "8/31/2017", "Supports specifying content db when restoring a site.");
		}

		// Token: 0x06014F58 RID: 85848 RVA: 0x00815C35 File Offset: 0x00813E35
		public static bool CheckSiteMovedExceptionKillSwitchActivated()
		{
			return SPKillSwitch.IsActivated(SPCommonKillSwitches.checkSiteMovedExceptionKillSwitch, "9/22/2017", "Check Site Moved exception in SPSite.TryGetSiteById.");
		}

		// Token: 0x06014F59 RID: 85849 RVA: 0x00815C4B File Offset: 0x00813E4B
		public static bool IsXGeoCheckEduLicenseKillSwitchActivated()
		{
			return SPKillSwitch.IsActivated(SPCommonKillSwitches.checkEduLicenseKillSwitch, "1/26/2018", "Check if multigeo tenant has edu license.");
		}

		// Token: 0x0400DA47 RID: 55879
		private static readonly Guid openWebWithRelativeUrlKillSwitch = new Guid("cd6978f8-e5d4-45a3-9b4c-0f22d05cf383");

		// Token: 0x0400DA48 RID: 55880
		private static readonly Guid registerOriginalSiteIdKillSwitch = new Guid("B272EB11-F973-46C8-B959-83EC861CA0D9");

		// Token: 0x0400DA49 RID: 55881
		private static readonly Guid immediateForceDeleteEnabledKillSwitch = new Guid("c1ac9295-2a4f-4d06-b3e9-b85c98cc414e");

		// Token: 0x0400DA4A RID: 55882
		private static readonly Guid addMovedSitesLogKillSwitch = new Guid("8899c2fb-6207-4f23-851a-1ff65103bd6a");

		// Token: 0x0400DA4B RID: 55883
		private static readonly Guid specifyContentDBDuringRestoreKillSwitch = new Guid("eb56d3c1-7f6e-43ac-8189-c21ab33238b6");

		// Token: 0x0400DA4C RID: 55884
		private static readonly Guid checkSiteMovedExceptionKillSwitch = new Guid("c3065b14-92cc-49a2-aea8-3eabfbe89fae");

		// Token: 0x0400DA4D RID: 55885
		private static readonly Guid checkEduLicenseKillSwitch = new Guid("d3448532-6d8e-4e0b-8896-5fffbe3b79f2");
	}
}
