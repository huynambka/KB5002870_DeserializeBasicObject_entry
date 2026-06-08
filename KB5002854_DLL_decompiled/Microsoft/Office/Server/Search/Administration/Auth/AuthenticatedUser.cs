using System;

namespace Microsoft.Office.Server.Search.Administration.Auth;

public class AuthenticatedUser
{
	public string Puid { get; private set; }

	public Guid TenantGuid { get; private set; }

	public AuthenticatedUser(string puid, Guid tenantGuid)
	{
		if (string.IsNullOrWhiteSpace(puid))
		{
			throw new ArgumentNullException("puid");
		}
		Puid = puid;
		TenantGuid = tenantGuid;
	}
}
