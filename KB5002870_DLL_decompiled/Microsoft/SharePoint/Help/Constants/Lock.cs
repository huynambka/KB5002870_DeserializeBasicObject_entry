namespace Microsoft.SharePoint.Help.Constants;

internal class Lock
{
	internal const string LockDir = "Lock";

	internal const string LockFileSuffixAfterHCNamespace = ".Lock.Txt";

	internal const int MaxAgeInMinutesOfLockFileBeforeForceDelete = 15;

	internal const string LockParamNameMns = "/mns";

	internal const string LockParamNameLoc = "/loc";

	internal const string LockParamNameActiveGuid = "/activeguid";

	internal const string LockParamNameYyyyUtcCreated = "/yyyy-mm-dd_hh:mm:ssZ_utc_created";

	internal const string LockParamNameYyyyUtcBecomesOld = "/yyyy-mm-dd_hh:mm:ssZ_utc_becomesold";
}
