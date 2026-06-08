using System.Security.Principal;

namespace Microsoft.Office.Server.Search.ContentProcessing.Hybrid;

public class AdUserInfo
{
	public SecurityIdentifier OnPremisesSecurityIdentifier { get; set; }

	public string Mail { get; set; }

	public string UserPrincipalName { get; set; }

	public string DisplayName { get; set; }
}
