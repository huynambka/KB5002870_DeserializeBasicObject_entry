using System.CodeDom.Compiler;
using System.Diagnostics;
using System.ServiceModel;
using System.ServiceModel.Channels;

namespace Microsoft.SharePoint.Spx.WebSite.SearchService;

[DebuggerStepThrough]
[GeneratedCode("System.ServiceModel", "3.0.0.0")]
public class SearchServiceClient : ClientBase<ISearchService>, ISearchService
{
	public SearchServiceClient()
	{
	}

	public SearchServiceClient(string endpointConfigurationName)
		: base(endpointConfigurationName)
	{
	}

	public SearchServiceClient(string endpointConfigurationName, string remoteAddress)
		: base(endpointConfigurationName, remoteAddress)
	{
	}

	public SearchServiceClient(string endpointConfigurationName, EndpointAddress remoteAddress)
		: base(endpointConfigurationName, remoteAddress)
	{
	}

	public SearchServiceClient(Binding binding, EndpointAddress remoteAddress)
		: base(binding, remoteAddress)
	{
	}

	public SearchResponse Search(SearchRequest request)
	{
		return base.Channel.Search(request);
	}
}
