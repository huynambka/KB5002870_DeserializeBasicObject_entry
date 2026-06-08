using System.Collections.Generic;

namespace Microsoft.SharePoint.Taxonomy.Internal.Hybrid;

internal class SharePointOnlineUserPrincipalNameMapper : UserPrincipalNameMapper
{
	internal override Dictionary<string, string> GetMappedUserPrincipalNamesInCloud(IEnumerable<string> onPremisesPrincipalNames)
	{
		return GetMappedUserWithoutConversion(onPremisesPrincipalNames);
	}

	internal override Dictionary<string, string> GetMappedPrincipalNamesInOnPremises(IEnumerable<string> cloudUserPrincipalNames)
	{
		return GetMappedUserWithoutConversion(cloudUserPrincipalNames);
	}

	private static Dictionary<string, string> GetMappedUserWithoutConversion(IEnumerable<string> userNames)
	{
		Dictionary<string, string> dictionary = new Dictionary<string, string>();
		foreach (string userName in userNames)
		{
			dictionary[userName] = userName;
		}
		return dictionary;
	}
}
