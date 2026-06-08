using System;
using Microsoft.SharePoint.Internal;

namespace Microsoft.SharePoint.Utilities;

internal static class SPCommonKillSwitches
{
	private static readonly Guid openWebWithRelativeUrlKillSwitch = new Guid("cd6978f8-e5d4-45a3-9b4c-0f22d05cf383");

	private static readonly Guid registerOriginalSiteIdKillSwitch = new Guid("B272EB11-F973-46C8-B959-83EC861CA0D9");

	private static readonly Guid immediateForceDeleteEnabledKillSwitch = new Guid("c1ac9295-2a4f-4d06-b3e9-b85c98cc414e");

	private static readonly Guid addMovedSitesLogKillSwitch = new Guid("8899c2fb-6207-4f23-851a-1ff65103bd6a");

	private static readonly Guid specifyContentDBDuringRestoreKillSwitch = new Guid("eb56d3c1-7f6e-43ac-8189-c21ab33238b6");

	private static readonly Guid checkSiteMovedExceptionKillSwitch = new Guid("c3065b14-92cc-49a2-aea8-3eabfbe89fae");

	private static readonly Guid checkEduLicenseKillSwitch = new Guid("d3448532-6d8e-4e0b-8896-5fffbe3b79f2");

	public static bool IsStorageTracesKillSwitchActivated()
	{
		Guid id = new Guid("76d9d353-2da7-4039-92b9-e6a9ac13b0cb");
		return SPKillSwitch.IsActivated(id, "05/24/2017", "StorageTracesKillSwitch");
	}

	public static bool IsOpenWebWithRelativeUrlKillSwitchActivated()
	{
		return SPKillSwitch.IsActivated(openWebWithRelativeUrlKillSwitch, "7/5/2017", "Open Web with Relative Url during EnsureSiteFeatureUpgraded.");
	}

	public static bool RemoveStorageLockKillSwitchActivated()
	{
		Guid id = new Guid("190f0547-6b60-4d59-b902-547f8300d0ae");
		return SPKillSwitch.IsActivated(id, "07/10/2017", "StorageLockKillSwitch");
	}

	public static bool CheckStorageQuotaCorrectnessKillSwitchActivated()
	{
		Guid id = new Guid("58b3468d-3db0-486d-9dc1-65574e16cc38");
		return SPKillSwitch.IsActivated(id, "07/10/2017", "CheckStorageQuotaCorrectnessKillSwitch");
	}

	public static bool IsRegisterOriginalSiteIdKillSwitchActivated()
	{
		return SPKillSwitch.IsActivated(registerOriginalSiteIdKillSwitch, "8/12/2017", "registerOriginalSiteId to moved site table once a redirection site created during cross geo site move.");
	}

	public static bool IsImmediateForceDeleteEnabled()
	{
		return SPKillSwitch.IsActivated(immediateForceDeleteEnabledKillSwitch, "8/16/2017", "immediateForceDeleteEnabledKillSwitch to force delete a site immedidately when restore failed.");
	}

	public static bool IsAddMovedSitesLogKillSwitchEnabled()
	{
		return SPKillSwitch.IsActivated(addMovedSitesLogKillSwitch, "8/21/2017", "add logs for moved site for troubleshooting.");
	}

	public static bool IsSpecifyContentDBDuringRestoreKillSwitchActivated()
	{
		return SPKillSwitch.IsActivated(specifyContentDBDuringRestoreKillSwitch, "8/31/2017", "Supports specifying content db when restoring a site.");
	}

	public static bool CheckSiteMovedExceptionKillSwitchActivated()
	{
		return SPKillSwitch.IsActivated(checkSiteMovedExceptionKillSwitch, "9/22/2017", "Check Site Moved exception in SPSite.TryGetSiteById.");
	}

	public static bool IsXGeoCheckEduLicenseKillSwitchActivated()
	{
		return SPKillSwitch.IsActivated(checkEduLicenseKillSwitch, "1/26/2018", "Check if multigeo tenant has edu license.");
	}
}
