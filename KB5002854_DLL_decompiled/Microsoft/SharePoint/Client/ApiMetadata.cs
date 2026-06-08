using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.ServiceModel;
using Microsoft.SharePoint.Client.Rest;

namespace Microsoft.SharePoint.Client;

[ClientCallableType(ServerTypeId = "6c6fabe6-c57d-4137-924c-93b5755f9c1c", ValueObject = false, ClientLibraryTargets = ClientLibraryTargets.RESTful)]
public sealed class ApiMetadata : IExtension<OperationContext>
{
	private TypeInformationCollection m_typeInfoCollection;

	[ClientCallable]
	public static ApiMetadata Current
	{
		get
		{
			if (ClientServiceOperationContext.Current == null)
			{
				return null;
			}
			ApiMetadata apiMetadata = ClientServiceOperationContext.Current.OperationContext.Extensions.Find<ApiMetadata>();
			if (apiMetadata == null)
			{
				apiMetadata = new ApiMetadata();
				ClientServiceOperationContext.Current.OperationContext.Extensions.Add(apiMetadata);
			}
			return apiMetadata;
		}
	}

	[ClientCallable]
	public TypeInformationCollection Types
	{
		get
		{
			if (m_typeInfoCollection == null)
			{
				if (ClientServiceOperationContext.Current != null && ClientServiceOperationContext.Current.ProxyContext != null)
				{
					ProxyContext proxyContext = ClientServiceOperationContext.Current.ProxyContext;
					List<EdmModelProvider> list = new List<EdmModelProvider>();
					list.Add(new ClientCallableEdmModelProvider());
					list.AddRange(ProxyMap.CreateEdmModelProviders(proxyContext.ServiceHost));
					m_typeInfoCollection = new TypeInformationCollection(list, proxyContext);
				}
				else
				{
					m_typeInfoCollection = new TypeInformationCollection(Enumerable.Empty<TypeInformation>());
				}
			}
			return m_typeInfoCollection;
		}
	}

	private ApiMetadata()
	{
		if (ClientServiceOperationContext.Current != null && ClientServiceOperationContext.Current.ProxyContext != null && !ClientServiceOperationContext.Current.ProxyContext.ServiceHost.ClientRequestServiceSettings.ApiMetadataEnabled)
		{
			ClientServiceOperationContext.Current.ProxyContext.ServiceHost.SendTraceTag(2213400u, TraceLevel.Error, "The API metadata is not enabled");
			throw new ResourceNotFoundException();
		}
	}

	void IExtension<OperationContext>.Attach(OperationContext owner)
	{
	}

	void IExtension<OperationContext>.Detach(OperationContext owner)
	{
	}
}
