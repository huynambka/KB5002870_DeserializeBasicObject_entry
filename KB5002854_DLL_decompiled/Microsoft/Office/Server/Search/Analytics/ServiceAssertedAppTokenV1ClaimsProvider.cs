using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;

namespace Microsoft.Office.Server.Search.Analytics;

internal class ServiceAssertedAppTokenV1ClaimsProvider : ClaimsProvider
{
	private const string VersionName = "service_asserted_app_v1";

	public override IEnumerable<Claim> GetClaims()
	{
		List<Claim> list = new List<Claim>();
		list.Add(new Claim("ver", "service_asserted_app_v1"));
		list.Add(new Claim("appid", AppId));
		list.Add(new Claim("tid", TenantId));
		list.Add(new Claim("actortoken", ActorToken));
		List<Claim> list2 = list;
		if (!string.IsNullOrEmpty(Scopes))
		{
			string[] source = Scopes.Split(' ');
			list2.AddRange(source.Select((string role) => new Claim("roles", role)));
		}
		return list2;
	}
}
