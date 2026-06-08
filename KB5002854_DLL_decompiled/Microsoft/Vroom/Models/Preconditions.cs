using System;
using System.Net.Http;

namespace Microsoft.Vroom.Models;

internal class Preconditions : PreconditionsBase
{
	public Preconditions(HttpMethod method)
		: base(method)
	{
	}

	public Preconditions(HttpRequestMessage message)
		: base(message)
	{
	}

	public override bool ValidateTag(string headerTag, IHaveTag containsTag)
	{
		string value = null;
		if (headerTag.StartsWith("\"c:", StringComparison.OrdinalIgnoreCase))
		{
			IHaveCTag val = (IHaveCTag)(object)((containsTag is IHaveCTag) ? containsTag : null);
			if (val != null)
			{
				value = val.CTag;
			}
		}
		else
		{
			IHaveETag val2 = (IHaveETag)(object)((containsTag is IHaveETag) ? containsTag : null);
			if (val2 != null)
			{
				value = val2.ETag;
			}
		}
		return headerTag.Equals(value, StringComparison.OrdinalIgnoreCase);
	}
}
