using System;

namespace Microsoft.SharePoint.Client;

internal sealed class DefaultClientValue : ClientValue
{
	internal override bool? IsNull => null;

	internal DefaultClientValue(ProxyContext proxyContext)
		: base(proxyContext)
	{
	}

	public override T ConvertTo<T>()
	{
		return default(T);
	}

	internal override object ConvertTo(Type expectedType)
	{
		return Utility.GetDefaultValue(expectedType);
	}
}
