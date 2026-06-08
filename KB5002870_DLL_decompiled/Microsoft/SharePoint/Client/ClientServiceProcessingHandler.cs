using System;

namespace Microsoft.SharePoint.Client;

public abstract class ClientServiceProcessingHandler
{
	protected internal virtual void Initialize(ClientServiceHost serviceHost)
	{
	}

	protected internal virtual bool TryGetErrorInformation(Exception ex, out ErrorInformation errorInformation)
	{
		errorInformation = null;
		return false;
	}

	protected internal virtual bool TryStartChangeSet()
	{
		return false;
	}

	protected internal virtual bool TryEndChangeSet(bool failedChangeSet)
	{
		return false;
	}

	protected internal virtual bool TryNormalizeRESTfulRequest(RESTfulRequestInfo originalRequest, out RESTfulRequestInfo normalizedRequest)
	{
		normalizedRequest = null;
		return false;
	}
}
