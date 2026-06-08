using System;
using System.Security.Principal;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000B60 RID: 2912
	internal static class SPServiceApplicationProvisioningAssistant
	{
		// Token: 0x06007C2D RID: 31789 RVA: 0x0038FB80 File Offset: 0x0038DD80
		internal static void ExecuteProvisioningTask(SPServiceApplicationProvisioningTask provisioningTask, SPServiceApplication serviceApplication, WindowsIdentity identity, Guid correlationId)
		{
			try
			{
				if (Guid.Empty != correlationId)
				{
					ULS.CorrelationStart(correlationId);
				}
				if (null == serviceApplication)
				{
					throw new ArgumentNullException("serviceApplication");
				}
				if (identity == null)
				{
					throw new ArgumentNullException("identity");
				}
				ULS.SendTraceTag(1685076074U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "The asynchronous provisioning operation will run as the originating user {0}.", new object[] { identity.Name });
				using (identity.Impersonate())
				{
					if (SPServiceApplicationProvisioningTask.Provision == provisioningTask)
					{
						ULS.SendTraceTag(1685076075U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Starting provisioning operation for service application '{0}'.", new object[] { serviceApplication.ToString() });
						serviceApplication.Provision();
					}
					else
					{
						if (SPServiceApplicationProvisioningTask.Unprovision != provisioningTask)
						{
							ULS.SendTraceTag(1685076077U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "An invalid provisioning task was specified for service application '{0}'.", new object[] { serviceApplication.ToString() });
							throw new NotSupportedException();
						}
						ULS.SendTraceTag(1685076076U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Starting unprovisioning operation for service application '{0}'.", new object[] { serviceApplication.ToString() });
						serviceApplication.Unprovision(false);
					}
				}
				ULS.SendTraceTag(1685076078U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "The provisioning operation on service application '{0}' has completed successfully.", new object[] { serviceApplication.ToString() });
			}
			finally
			{
				if (Guid.Empty != correlationId)
				{
					ULS.CorrelationEnd();
				}
			}
		}
	}
}
