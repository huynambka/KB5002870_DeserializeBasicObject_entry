using System.Collections.Generic;
using System.Linq;

namespace Microsoft.Office.Web.Common.Util;

public static class ScrubbedIpAddressResultExtensions
{
	public static string ToShortString(this IEnumerable<ScrubbedIpAddressResult> results)
	{
		return string.Join(", ", results.Select((ScrubbedIpAddressResult entry) => entry.ToShortString()));
	}

	public static string ToLongString(this IEnumerable<ScrubbedIpAddressResult> results)
	{
		return string.Join(", ", results.Select((ScrubbedIpAddressResult entry) => entry.ToString()));
	}
}
