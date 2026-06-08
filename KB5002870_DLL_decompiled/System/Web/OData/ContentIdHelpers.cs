using System.Collections.Generic;
using System.Net.Http;

namespace System.Web.OData;

internal static class ContentIdHelpers
{
	public static string ResolveContentId(string url, IDictionary<string, string> contentIdToLocationMapping)
	{
		int startIndex = 0;
		while (true)
		{
			startIndex = url.IndexOf('$', startIndex);
			if (startIndex == -1)
			{
				break;
			}
			int i;
			for (i = 0; startIndex + i < url.Length - 1 && IsContentIdCharacter(url[startIndex + i + 1]); i++)
			{
			}
			if (i > 0)
			{
				string key = url.Substring(startIndex + 1, i);
				if (contentIdToLocationMapping.TryGetValue(key, out var value))
				{
					return value + url.Substring(startIndex + 1 + i);
				}
			}
			startIndex++;
		}
		return url;
	}

	public static void AddLocationHeaderToMapping(HttpResponseMessage response, IDictionary<string, string> contentIdToLocationMapping, string contentId)
	{
		if (response.Headers.Location != null)
		{
			contentIdToLocationMapping.Add(contentId, response.Headers.Location.AbsoluteUri);
		}
	}

	private static bool IsContentIdCharacter(char c)
	{
		switch (c)
		{
		case '-':
		case '.':
		case '_':
		case '~':
			return true;
		default:
			return char.IsLetterOrDigit(c);
		}
	}
}
