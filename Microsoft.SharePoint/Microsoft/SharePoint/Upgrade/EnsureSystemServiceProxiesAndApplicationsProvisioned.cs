using System;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Administration.Claims;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x020031BF RID: 12735
	[TargetSchemaVersion("4.0.7.0")]
	internal class EnsureSystemServiceProxiesAndApplicationsProvisioned : SPFarmAction
	{
		// Token: 0x17009D2B RID: 40235
		// (get) Token: 0x0601E6EA RID: 124650 RVA: 0x00A7B379 File Offset: 0x00A79579
		public override string Description
		{
			get
			{
				return "Ensure that the default system service proxies and applications are installed and provisioned";
			}
		}

		// Token: 0x0601E6EB RID: 124651 RVA: 0x00A7B380 File Offset: 0x00A79580
		public override void Upgrade()
		{
			SPFarm farm = base.Farm;
			base.Log.DebugTag(2458320U, "Ensuring the default SPSecurityTokenServiceApplication is created and provisioned");
			SPSecurityTokenServiceApplication spsecurityTokenServiceApplication = SPSecurityTokenServiceApplication.EnsureDefaultApplication();
			spsecurityTokenServiceApplication.Provision();
			SPTopologyWebServiceProxy sptopologyWebServiceProxy = base.Farm.ServiceProxies.GetValue<SPTopologyWebServiceProxy>(SPConstants.DefaultLocalObjectName);
			if (null == sptopologyWebServiceProxy)
			{
				base.Log.DebugTag(2458321U, "Creating the SPTopologyWebServiceProxy.");
				sptopologyWebServiceProxy = new SPTopologyWebServiceProxy(SPConstants.DefaultLocalObjectName, farm);
				sptopologyWebServiceProxy.Update();
			}
			base.Log.DebugTag(2458322U, "Provisioning the SPTopologyWebServiceProxy.");
			sptopologyWebServiceProxy.Provision();
			base.Log.DebugTag(2458323U, "Ensuring the default SPTopologyWebServiceApplication is created and provisioned");
			SPTopologyWebServiceApplication.EnsureDefaultApplication();
		}
	}
}
