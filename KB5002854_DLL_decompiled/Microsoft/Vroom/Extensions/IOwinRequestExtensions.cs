using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.OneDrive.Utilities;
using Microsoft.Owin;

namespace Microsoft.Vroom.Extensions;

internal static class IOwinRequestExtensions
{
	public static bool WasPreferenceSpecified(this IOwinRequest owinRequest, string preferenceName)
	{
		ObjectExtensions.ThrowIfArgumentNull((object)owinRequest, "owinRequest");
		ObjectExtensions.ThrowIfArgumentNull((object)preferenceName, "preferenceName");
		bool result = false;
		string[] value = null;
		if (((IDictionary<string, string[]>)owinRequest.Headers).TryGetValue("Prefer", out value))
		{
			result = value.Any((string x) => preferenceName.Equals(x, StringComparison.OrdinalIgnoreCase));
		}
		return result;
	}
}
