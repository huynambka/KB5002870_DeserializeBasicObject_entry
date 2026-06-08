using Microsoft.SharePoint;

namespace Microsoft.Office.Server.UserProfiles;

internal class SynchSPs
{
	internal const int k_nSynchBatchSize = 10;

	internal const string sprocUS_GetChangedGroups = "profilesynch_US_GetChangedGroups";

	internal const string sprocUS_GetChangedLanguageAndRegionProfiles = "profilesynch_US_GetChangedLanguageAndRegionProfiles";

	internal const string sprocUS_GetChangedProfiles = "profilesynch_US_GetChangedProfiles";

	internal static byte[] GetSidParamValue(SPUser user)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}
}
