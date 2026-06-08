using System;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint;

[ClientCallableType(ServerTypeId = "{19E49AB8-90D1-44e1-B186-FACE114707F5}")]
internal class AlternateUrl
{
	private Uri m_requestUri;

	private SPUrlZone m_zone;

	[ClientCallableProperty]
	public Uri Uri => m_requestUri;

	[ClientCallableProperty]
	public SPUrlZone UrlZone => m_zone;

	public AlternateUrl(string incomingUrl, SPUrlZone urlZone)
		: this(new Uri(incomingUrl), urlZone)
	{
	}

	public AlternateUrl(Uri requestUri, SPUrlZone zone)
	{
		if (!IsValidUrl(requestUri) || !IsValidUrlZone(zone))
		{
			throw new ArgumentException(SPResource.GetString("AlternateUrlInvalidFormat"));
		}
		m_requestUri = requestUri;
		m_zone = zone;
	}

	private static bool IsValidUrl(Uri uri)
	{
		if (uri.PathAndQuery != "/")
		{
			return false;
		}
		return true;
	}

	private static bool IsValidUrlZone(SPUrlZone urlZone)
	{
		if (urlZone < SPUrlZone.Default || urlZone > SPUrlZone.Extranet)
		{
			return false;
		}
		return true;
	}
}
