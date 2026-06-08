using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Administration.Claims;

namespace Microsoft.SharePoint.Upgrade;

[TargetSchemaVersion("4.0.7.0")]
internal class EnsureSystemServiceProxiesAndApplicationsProvisioned : SPFarmAction
{
	public override string Description => "Ensure that the default system service proxies and applications are installed and provisioned";

	public override void Upgrade()
	{
		SPFarm farm = base.Farm;
		base.Log.DebugTag(2458320u, "Ensuring the default SPSecurityTokenServiceApplication is created and provisioned");
		SPSecurityTokenServiceApplication sPSecurityTokenServiceApplication = SPSecurityTokenServiceApplication.EnsureDefaultApplication();
		sPSecurityTokenServiceApplication.Provision();
		SPTopologyWebServiceProxy sPTopologyWebServiceProxy = base.Farm.ServiceProxies.GetValue<SPTopologyWebServiceProxy>(SPConstants.DefaultLocalObjectName);
		if (null == sPTopologyWebServiceProxy)
		{
			base.Log.DebugTag(2458321u, "Creating the SPTopologyWebServiceProxy.");
			sPTopologyWebServiceProxy = new SPTopologyWebServiceProxy(SPConstants.DefaultLocalObjectName, farm);
			sPTopologyWebServiceProxy.Update();
		}
		base.Log.DebugTag(2458322u, "Provisioning the SPTopologyWebServiceProxy.");
		sPTopologyWebServiceProxy.Provision();
		base.Log.DebugTag(2458323u, "Ensuring the default SPTopologyWebServiceApplication is created and provisioned");
		SPTopologyWebServiceApplication.EnsureDefaultApplication();
	}
}
