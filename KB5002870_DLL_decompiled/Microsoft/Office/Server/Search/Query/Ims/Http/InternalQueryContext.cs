using System;
using System.Collections.Generic;
using System.IdentityModel.Tokens;
using System.Security.Principal;
using Microsoft.IdentityModel.Claims;
using Microsoft.Office.Server.Search.Query.Http;

namespace Microsoft.Office.Server.Search.Query.Ims.Http;

internal class InternalQueryContext
{
	public Guid SiteSubscriptionId { get; set; }

	public SearchScope SearchScope { get; set; }

	public List<Claim> Claims { get; set; }

	public SecurityToken BootstrapToken { get; set; }

	public InternalQueryContext()
	{
		Claims = new List<Claim>();
		SiteSubscriptionId = Guid.Empty;
		SearchScope = Constants.NotAuthenticatedScope;
		BootstrapToken = null;
	}

	public IPrincipal GetClaimsPrincipal()
	{
		return ClaimsUtils.GetClaimsPrincipal(Claims, BootstrapToken);
	}
}
