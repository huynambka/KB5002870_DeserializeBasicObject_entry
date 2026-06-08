using System.ServiceModel;

namespace Microsoft.SharePoint.SoapServer;

[ServiceContract(Namespace = "http://schemas.microsoft.com/sharepoint/soap/")]
public interface IEmbedDataService
{
	SPEmbedData GetEmbedableCode(string url);
}
