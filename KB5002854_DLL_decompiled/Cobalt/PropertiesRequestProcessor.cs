using System.Collections.Generic;
using System.Linq;

namespace Cobalt;

public class PropertiesRequestProcessor : RequestExecutor
{
	private readonly HostMetadataStore _hostMetadataStore;

	public PropertiesRequestProcessor(HostMetadataStore hostMetadataStore)
	{
		_hostMetadataStore = hostMetadataStore;
	}

	public override bool HandlesRequest(Request request)
	{
		return request.RequestCategory == RequestCategory.Properties;
	}

	protected override void OnExecuteRequest(Request request)
	{
		if (request is PropertyGetRequest)
		{
			HandleGetRequest((PropertyGetRequest)request);
			return;
		}
		if (request is PropertyEnumerateRequest)
		{
			HandleEnumerateRequest((PropertyEnumerateRequest)request);
			return;
		}
		throw new ErrorExceptionTag(23414092u, ErrorValue.RequestNotSupported);
	}

	private void HandleGetRequest(PropertyGetRequest getRequest)
	{
		getRequest.Output = new PropertyGetRequest.OutputType
		{
			Values = new Dictionary<string, string>()
		};
		List<HostMetadataStore.KeyQuery> list = getRequest.Input.PropertyIds.Select((string prop) => new HostMetadataStore.KeyQuery
		{
			Key = prop
		}).ToList();
		_hostMetadataStore.ExecuteQuery(list);
		foreach (HostMetadataStore.KeyQuery item in list)
		{
			getRequest.Output.Values[item.Key] = ((item.Value != null) ? item.Value.Value.SerializeToXmlText() : null);
		}
		getRequest.SetCompletedSuccessfully();
	}

	private void HandleEnumerateRequest(PropertyEnumerateRequest enumerateRequest)
	{
		throw new ErrorExceptionTag(23414093u, ErrorValue.RequestNotSupported);
	}
}
