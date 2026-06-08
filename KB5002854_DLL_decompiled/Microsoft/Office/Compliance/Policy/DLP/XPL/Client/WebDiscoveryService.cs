using System;
using System.Threading.Tasks;

namespace Microsoft.Office.Compliance.Policy.DLP.XPL.Client;

public class WebDiscoveryService : IDiscoveryService
{
	public Uri GetServiceInstance(object context, Guid transactionId, string applicationId, int apiVersion)
	{
		throw new NotImplementedException("GetServiceInstance not implemented yet.");
	}

	public Task<Uri> GetServiceInstanceAsync(object context, Guid transactionId, string applicationId, int apiVersion)
	{
		throw new NotImplementedException("GetServiceInstanceAsync not implemented yet.");
	}
}
