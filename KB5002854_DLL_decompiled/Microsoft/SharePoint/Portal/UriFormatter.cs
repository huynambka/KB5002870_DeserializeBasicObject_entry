using System;

namespace Microsoft.SharePoint.Portal;

[Obsolete]
internal sealed class UriFormatter
{
	private static readonly Uri s_DummyBaseUri = new Uri("http://localhost");

	private UriFormatter()
	{
	}

	internal static string FormatAbsoluteUri(string uri)
	{
		if (uri == null || uri.Length == 0)
		{
			return null;
		}
		return FormatAbsoluteUri(new Uri(uri));
	}

	internal static string FormatAbsoluteUri(Uri uri)
	{
		string text = null;
		if (null != uri)
		{
			text = uri.AbsoluteUri;
			if (text[checked(text.Length - 1)] != '/')
			{
				text += "/";
			}
		}
		return text;
	}

	internal static string FormatRelativeUri(string relativeUri)
	{
		string text;
		if (relativeUri == null)
		{
			text = null;
		}
		else if (relativeUri.Length == 0)
		{
			text = "/";
		}
		else
		{
			Uri uri = new Uri(s_DummyBaseUri, relativeUri);
			text = uri.AbsolutePath;
			if (text[0] != '/')
			{
				text = "/" + text;
			}
			if (text[checked(text.Length - 1)] != '/')
			{
				text += "/";
			}
		}
		return text;
	}
}
