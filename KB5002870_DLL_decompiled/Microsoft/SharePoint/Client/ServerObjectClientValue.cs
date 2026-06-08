using System;
using System.Globalization;

namespace Microsoft.SharePoint.Client;

internal sealed class ServerObjectClientValue : ClientValue
{
	private object m_value;

	internal override bool? IsNull => m_value == null;

	internal ServerObjectClientValue(ProxyContext proxyContext, object value)
		: base(proxyContext)
	{
		m_value = value;
	}

	public override T ConvertTo<T>()
	{
		if (m_value == null)
		{
			return default(T);
		}
		if (m_value is T)
		{
			return (T)m_value;
		}
		try
		{
			return (T)Convert.ChangeType(m_value, typeof(T), CultureInfo.InvariantCulture);
		}
		catch
		{
			throw new ClientServiceException(Resources.GetString("CannotDeserializeData", typeof(T).FullName));
		}
	}

	internal override object ConvertTo(Type expectedType)
	{
		if (m_value == null)
		{
			return Utility.GetDefaultValue(expectedType);
		}
		if (expectedType.IsAssignableFrom(m_value.GetType()))
		{
			return m_value;
		}
		try
		{
			return Convert.ChangeType(m_value, expectedType, CultureInfo.InvariantCulture);
		}
		catch
		{
			throw new ClientServiceException(Resources.GetString("CannotDeserializeData", expectedType.FullName));
		}
	}
}
