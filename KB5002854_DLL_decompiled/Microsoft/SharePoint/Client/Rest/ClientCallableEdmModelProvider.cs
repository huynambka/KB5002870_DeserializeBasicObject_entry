using System.Collections.Generic;
using Microsoft.Data.Edm;

namespace Microsoft.SharePoint.Client.Rest;

internal sealed class ClientCallableEdmModelProvider : EdmModelProvider
{
	protected internal override IEdmModel GetEdmModel(ProxyContext proxyContext, EdmModelUsage usage)
	{
		return ClientCallableEdmModelBuilder.GetInstance(proxyContext).EdmModel;
	}

	protected internal override IEdmModel GetEdmModel(ProxyContext proxyContext, EdmModelUsage usage, object target)
	{
		return GetEdmModel(proxyContext, usage);
	}

	protected internal override IEnumerable<TypeInformation> GetTypes(ProxyContext proxyContext)
	{
		return ApiMetadataBuilder.GetInstance(proxyContext).Types;
	}
}
