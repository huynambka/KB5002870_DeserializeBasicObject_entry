using System;
using System.Collections.Generic;
using System.Linq;

namespace Microsoft.OData;

internal sealed class HttpHeaderValue : Dictionary<string, HttpHeaderValueElement>
{
	internal HttpHeaderValue()
		: base((IEqualityComparer<string>)StringComparer.OrdinalIgnoreCase)
	{
	}

	public override string ToString()
	{
		if (base.Count != 0)
		{
			return string.Join(",", base.Values.Select((HttpHeaderValueElement element) => element.ToString()).ToArray());
		}
		return null;
	}
}
