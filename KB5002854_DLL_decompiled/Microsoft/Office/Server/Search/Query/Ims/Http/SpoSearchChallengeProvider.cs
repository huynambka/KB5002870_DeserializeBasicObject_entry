using System.Collections.Concurrent;
using Microsoft.Office.Server.Search.WebServices.Authentication;

namespace Microsoft.Office.Server.Search.Query.Ims.Http;

public class SpoSearchChallengeProvider : ISearchChallengeProvider
{
	private ConcurrentDictionary<string, string> spoChallenge = new ConcurrentDictionary<string, string>();

	public string GetChallenge(string realm)
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Expected O, but got Unknown
		if (!string.IsNullOrEmpty(realm))
		{
			if (!spoChallenge.TryGetValue(realm, out var value))
			{
				ChameleonChallenge val = new ChameleonChallenge(realm);
				value = val.EncodeBearerChallenge();
				spoChallenge.TryAdd(realm, value);
			}
			return value;
		}
		return string.Empty;
	}
}
