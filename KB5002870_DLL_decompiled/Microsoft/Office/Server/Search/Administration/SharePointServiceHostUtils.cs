using System.ServiceModel;
using System.ServiceModel.Description;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Administration;

namespace Microsoft.Office.Server.Search.Administration;

internal static class SharePointServiceHostUtils
{
	internal static bool ValidateServiceHost(ServiceHost serviceHost)
	{
		bool result = true;
		if (serviceHost.Credentials.ServiceCertificate.Certificate == null)
		{
			result = false;
			ULS.SendTraceTag(19977357u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Monitorable, "SearchServiceHostFactoryBase.ValidateServiceHost: Unable to find service certificate");
		}
		if (!(serviceHost.Authorization.ServiceAuthorizationManager is SPIisWebServiceAuthorizationManager))
		{
			result = false;
			ULS.SendTraceTag(19977358u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Monitorable, "SearchServiceHostFactoryBase.ValidateServiceHost: Unable to find service authorization manager of correct type");
		}
		foreach (ServiceEndpoint endpoint in serviceHost.Description.Endpoints)
		{
			if (!endpoint.Behaviors.Contains(typeof(SPServiceContextBehavior)))
			{
				result = false;
				ULS.SendTraceTag(19977359u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Monitorable, "SearchServiceHostFactoryBase.ValidateServiceHost: Unable to find service context behavior of correct type");
			}
		}
		return result;
	}
}
