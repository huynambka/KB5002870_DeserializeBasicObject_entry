using System.Collections.Generic;

namespace Microsoft.SharePoint.Administration;

internal class SPAppPermissionRequestPrincipalCreationInfo
{
	private List<string> m_endpointAuthorities = new List<string>();

	public bool InternalAppPrincipal { get; set; }

	public List<string> EndpointAuthorities => m_endpointAuthorities;

	public string RedirectUrl { get; set; }

	public string AppSecret { get; set; }

	public bool AutoDeployed { get; set; }
}
