using System.Security;
using System.Security.Policy;

namespace Microsoft.SharePoint;

internal class SPHostSecurityManager : HostSecurityManager
{
	public override HostSecurityManagerOptions Flags => HostSecurityManagerOptions.HostAppDomainEvidence;

	public override Evidence ProvideAppDomainEvidence(Evidence inputEvidence)
	{
		if (inputEvidence == null)
		{
			inputEvidence = new Evidence();
		}
		Zone hostEvidence = inputEvidence.GetHostEvidence<Zone>();
		if (hostEvidence == null)
		{
			hostEvidence = new Zone(SecurityZone.MyComputer);
			inputEvidence.AddHostEvidence(hostEvidence);
		}
		return inputEvidence;
	}
}
