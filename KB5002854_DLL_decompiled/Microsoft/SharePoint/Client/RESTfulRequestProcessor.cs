using System;
using System.Collections.Specialized;

namespace Microsoft.SharePoint.Client;

internal abstract class RESTfulRequestProcessor : RequestProcessor, IDisposable
{
	private ProxyContext m_proxyContext;

	public ProxyContext ProxyContext => m_proxyContext;

	internal abstract bool EnforceDataValidation { get; }

	internal abstract string RequestPath { get; }

	internal abstract NameValueCollection RequestQueryStrings { get; }

	internal abstract NamedClientValueCollection RequestValues { get; }

	internal abstract RESTfulCreateOperationContext RESTfulCreateOperationContext { get; }

	internal abstract RESTfulUpdateOperationContext RESTfulUpdateOperationContext { get; }

	public RESTfulRequestProcessor(ClientServiceHost serviceHost, ProxyContext proxyContext)
		: base(serviceHost)
	{
		if (proxyContext == null)
		{
			proxyContext = new ProxyContext(this);
		}
		m_proxyContext = proxyContext;
	}

	public abstract RestRequestResult ProcessRequest();

	public abstract void Dispose();

	internal abstract void UpdateEntityObjectWithRequestValues(object value);
}
