using System.ServiceModel;
using System.Threading.Tasks;

namespace Microsoft.Office.Web.Common;

[ServiceContract]
public interface IServiceHealthProvider
{
	[OperationContract(Name = "GetServiceHealthNoArgs")]
	Task<ServiceHealthResult> GetServiceHealth(string correlationId);

	[OperationContract(Name = "GetServiceHealthArgs")]
	Task<ServiceHealthResult> GetServiceHealth(string correlationId, string args);
}
