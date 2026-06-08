using System;
using Microsoft.Office.Server.Utilities;
using Microsoft.SharePoint.Administration;

namespace Microsoft.SharePoint.Portal.WebControls;

internal class PersistableSharePointUri
{
	private Uri uri;

	private Uri alternateAccessUri;

	public Uri PersistableUrl => uri;

	public Uri AlternateAccessUrl
	{
		get
		{
			if (alternateAccessUri == null)
			{
				alternateAccessUri = new Uri(new Uri(SPAlternateUrl.ContextUri.GetLeftPart(UriPartial.Authority)), uri);
			}
			return alternateAccessUri;
		}
	}

	public static PersistableSharePointUri Create(string uriAsString)
	{
		if (!TryCreate(uriAsString, out var persistableUri))
		{
			throw new UriFormatException();
		}
		return persistableUri;
	}

	public static PersistableSharePointUri Create(Uri uri)
	{
		if (!TryCreate(uri, out var persistableUri))
		{
			throw new UriFormatException();
		}
		return persistableUri;
	}

	public static bool TryCreate(string uriAsString, out PersistableSharePointUri persistableUri)
	{
		bool result = false;
		persistableUri = null;
		SPContext current = SPContext.Current;
		if (current != null && current.Web != null)
		{
			uriAsString = uriAsString.Replace("~Site", current.Web.ServerRelativeUrl.TrimEnd('/'));
		}
		if (current != null && current.Site != null)
		{
			uriAsString = uriAsString.Replace("~SiteCollection", current.Site.ServerRelativeUrl.TrimEnd('/'));
		}
		uriAsString = HttpEncodingUtility.UrlPathDecode(uriAsString);
		if (Uri.TryCreate(uriAsString, UriKind.RelativeOrAbsolute, out var result2))
		{
			result = TryCreate(result2, out persistableUri);
		}
		return result;
	}

	public static bool TryCreate(Uri uri, out PersistableSharePointUri persistableUri)
	{
		bool result = false;
		persistableUri = null;
		Uri result2;
		if (!uri.IsAbsoluteUri)
		{
			persistableUri = new PersistableSharePointUri(uri);
			result = true;
		}
		else if (Uri.TryCreate(HttpEncodingUtility.UrlPathDecode(uri.PathAndQuery), UriKind.Relative, out result2))
		{
			persistableUri = new PersistableSharePointUri(result2);
			result = true;
		}
		return result;
	}

	private PersistableSharePointUri(Uri uri)
	{
		this.uri = uri;
	}

	public override string ToString()
	{
		return uri.ToString();
	}
}
