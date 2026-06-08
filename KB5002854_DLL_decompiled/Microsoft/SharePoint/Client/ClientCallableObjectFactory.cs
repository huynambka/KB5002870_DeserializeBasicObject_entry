using System;

namespace Microsoft.SharePoint.Client;

public abstract class ClientCallableObjectFactory
{
	internal const char Separator = ':';

	internal const char CorrelationIdSeparator = '|';

	public virtual void Init(string[] objectIdHints)
	{
	}

	public abstract object GetObjectById(string objectId);

	internal object GetObjectByIdWithMonitoredScope(string objectId, ProxyContext proxyContext)
	{
		using IClientServiceMonitoredScope clientServiceMonitoredScope = proxyContext.ServiceHost.CreateMonitoredScope(GetType(), "getObjectById");
		try
		{
			return GetObjectById(objectId);
		}
		catch (Exception exception)
		{
			clientServiceMonitoredScope.LogException(exception);
			throw;
		}
	}
}
