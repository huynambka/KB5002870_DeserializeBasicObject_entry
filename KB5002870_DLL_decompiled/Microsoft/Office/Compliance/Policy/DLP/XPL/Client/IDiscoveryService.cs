using System;
using System.Threading.Tasks;

namespace Microsoft.Office.Compliance.Policy.DLP.XPL.Client;

public interface IDiscoveryService
{
	Uri GetServiceInstance(object context, Guid transactionId, string applicationId, int apiVersion);

	Task<Uri> GetServiceInstanceAsync(object context, Guid transactionId, string applicationId, int apiVersion);
}
