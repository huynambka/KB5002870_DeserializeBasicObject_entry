using System;
using System.Security.Principal;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.Administration;

internal static class SPServiceApplicationProvisioningAssistant
{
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
			ULS.SendTraceTag(1685076074u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "The asynchronous provisioning operation will run as the originating user {0}.", identity.Name);
			using (identity.Impersonate())
			{
				if (SPServiceApplicationProvisioningTask.Provision == provisioningTask)
				{
					ULS.SendTraceTag(1685076075u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Starting provisioning operation for service application '{0}'.", serviceApplication.ToString());
					serviceApplication.Provision();
				}
				else
				{
					if (SPServiceApplicationProvisioningTask.Unprovision != provisioningTask)
					{
						ULS.SendTraceTag(1685076077u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "An invalid provisioning task was specified for service application '{0}'.", serviceApplication.ToString());
						throw new NotSupportedException();
					}
					ULS.SendTraceTag(1685076076u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Starting unprovisioning operation for service application '{0}'.", serviceApplication.ToString());
					serviceApplication.Unprovision(deleteData: false);
				}
			}
			ULS.SendTraceTag(1685076078u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "The provisioning operation on service application '{0}' has completed successfully.", serviceApplication.ToString());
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
