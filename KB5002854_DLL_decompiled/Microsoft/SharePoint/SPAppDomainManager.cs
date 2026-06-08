using System;
using System.Security;

namespace Microsoft.SharePoint;

internal class SPAppDomainManager : AppDomainManager
{
	private SPHostSecurityManager hostSecurityManager = new SPHostSecurityManager();

	public override HostSecurityManager HostSecurityManager => hostSecurityManager;
}
