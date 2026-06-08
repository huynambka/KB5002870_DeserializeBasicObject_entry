using System.Collections.Generic;
using System.Security.Claims;

namespace Microsoft.Office.Server.Search.Analytics;

internal class AppAssertedUserV1ClaimsProvider : ClaimsProvider
{
	private const string VersionName = "app_asserted_user_v1";

	public override IEnumerable<Claim> GetClaims()
	{
		List<Claim> list = new List<Claim>();
		list.Add(new Claim("ver", "app_asserted_user_v1"));
		list.Add(new Claim("appid", AppId));
		list.Add(new Claim("tid", TenantId));
		list.Add(new Claim("appidacr", "2"));
		list.Add(new Claim("acr", "1"));
		list.Add(new Claim("actortoken", ActorToken));
		list.Add(new Claim("smtp", SmtpAddress));
		List<Claim> list2 = list;
		if (!string.IsNullOrEmpty(Scopes))
		{
			list2.Add(new Claim("scp", Scopes));
		}
		return list2;
	}
}
