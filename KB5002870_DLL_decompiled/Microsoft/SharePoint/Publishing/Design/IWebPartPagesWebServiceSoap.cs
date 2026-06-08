using System.ServiceModel;

namespace Microsoft.SharePoint.Publishing.Design;

[ServiceContract(Namespace = "http://microsoft.com/sharepoint/webpartpages")]
internal interface IWebPartPagesWebServiceSoap
{
	[OperationContract(Action = "http://microsoft.com/sharepoint/webpartpages/ExecuteProxyUpdates", ReplyAction = "*")]
	ExecuteProxyUpdatesResponse ExecuteProxyUpdates(ExecuteProxyUpdatesRequest request);
}
