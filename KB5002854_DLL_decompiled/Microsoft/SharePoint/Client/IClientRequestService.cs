using System.IO;
using System.ServiceModel;
using System.ServiceModel.Web;

namespace Microsoft.SharePoint.Client;

[ServiceContract(Namespace = "http://schemas.microsoft.com/sharepoint/soap/")]
public interface IClientRequestService
{
	[OperationContract]
	[WebInvoke(Method = "POST", UriTemplate = "ProcessQuery")]
	Stream ProcessQuery(Stream inputStream);

	[OperationContract]
	[WebInvoke(Method = "*", UriTemplate = "*")]
	Stream ProcessRestQuery(Stream inputStream);
}
