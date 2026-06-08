using System;

namespace Microsoft.SharePoint.Publishing.Internal.Administration;

internal class UrlHelper
{
	private UrlHelper()
	{
	}

	internal static string EnsureSlash(string url, bool isHead, bool hasSlash)
	{
		string text = url.Trim();
		if (isHead)
		{
			if (hasSlash)
			{
				if (text.StartsWith("/", StringComparison.OrdinalIgnoreCase))
				{
					return text;
				}
				return "/" + text;
			}
			if (text.StartsWith("/", StringComparison.OrdinalIgnoreCase))
			{
				return text.TrimStart('/');
			}
			return text;
		}
		if (hasSlash)
		{
			if (text.EndsWith("/", StringComparison.OrdinalIgnoreCase))
			{
				return text;
			}
			return text + "/";
		}
		if (text.EndsWith("/", StringComparison.OrdinalIgnoreCase))
		{
			return text.TrimEnd('/');
		}
		return text;
	}
}
