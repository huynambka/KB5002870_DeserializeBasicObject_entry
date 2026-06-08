using System.Collections.Generic;
using System.IdentityModel.Tokens;
using System.Net.Http;
using System.Security.Principal;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.IdentityModel.Claims;
using Microsoft.Office.Server.Search.Query.Http;
using Microsoft.Office.Server.Search.Query.Ims.Http;
using Microsoft.SharePoint.Internal;

namespace Microsoft.Office.Server.Search.WebServices;

internal class ChameleonPrincipalHandler : DelegatingHandler
{
	private IPrincipal ConstructClaimsPrincipal(HashSet<string> claims, SecurityToken bootstrapToken)
	{
		List<Claim> claims2 = ChameleonTools.DecodeClaims(claims);
		return ClaimsUtils.GetClaimsPrincipal(claims2, bootstrapToken);
	}

	protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
	{
		if (!SPKillSwitch.IsActivated(Constants.ChameleonClaimsPrincipalKillSwitch, "2018-02-14", "ChameleonClaimsPrincipalKillSwitch"))
		{
			object obj = request.Properties["X-Chameleon-Request"];
			ChameleonRequest val = (ChameleonRequest)((obj is ChameleonRequest) ? obj : null);
			SecurityToken bootstrapToken = request.Properties["BootstrapToken"] as SecurityToken;
			if (val != null && val.Claims != null)
			{
				IPrincipal value = ConstructClaimsPrincipal(val.Claims, bootstrapToken);
				request.Properties["AuthenticatedPrincipal"] = value;
			}
		}
		return await base.SendAsync(request, cancellationToken);
	}
}
