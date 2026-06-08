using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.ServiceModel;
using System.ServiceModel.Channels;

namespace Microsoft.SharePoint.Publishing.Design;

[DebuggerStepThrough]
[GeneratedCode("System.ServiceModel", "4.0.0.0")]
internal class WebPartPagesWebServiceSoapClient : ClientBase<IWebPartPagesWebServiceSoap>, IWebPartPagesWebServiceSoap
{
	public WebPartPagesWebServiceSoapClient(Binding binding, EndpointAddress remoteAddress)
		: base(binding, remoteAddress)
	{
	}

	[EditorBrowsable(EditorBrowsableState.Advanced)]
	ExecuteProxyUpdatesResponse IWebPartPagesWebServiceSoap.ExecuteProxyUpdates(ExecuteProxyUpdatesRequest request)
	{
		return base.Channel.ExecuteProxyUpdates(request);
	}

	public string ExecuteProxyUpdates(string updateData)
	{
		ExecuteProxyUpdatesRequest executeProxyUpdatesRequest = new ExecuteProxyUpdatesRequest();
		executeProxyUpdatesRequest.Body = new ExecuteProxyUpdatesRequestBody();
		executeProxyUpdatesRequest.Body.updateData = updateData;
		ExecuteProxyUpdatesResponse executeProxyUpdatesResponse = ((IWebPartPagesWebServiceSoap)this).ExecuteProxyUpdates(executeProxyUpdatesRequest);
		return executeProxyUpdatesResponse.Body.ExecuteProxyUpdatesResult;
	}
}
