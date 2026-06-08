using System;

namespace Microsoft.SharePoint.Client;

public abstract class ClientValue : IClientValue
{
	private ProxyContext m_proxyContext;

	public ProxyContext ProxyContext => m_proxyContext;

	internal abstract bool? IsNull { get; }

	internal ClientValue(ProxyContext proxyContext)
	{
		if (proxyContext == null)
		{
			throw new ArgumentNullException("proxyContext");
		}
		m_proxyContext = proxyContext;
	}

	public abstract T ConvertTo<T>();

	internal abstract object ConvertTo(Type expectedType);
}
