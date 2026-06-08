using System;
using System.Collections.Generic;
using Microsoft.SharePoint.Administration;

namespace Microsoft.Office.Server.Search.Query.SS14ImsLookup;

public class ZoneBasedUriLookup : IAlternateUriLookup
{
	private readonly IDictionary<string, string> urlMapping;

	private readonly IDictionary<string, string> reverseUrlMapping;

	public ZoneBasedUriLookup(IDictionary<string, string> urlMapping, IDictionary<string, string> reverseUrlMapping)
	{
		this.urlMapping = urlMapping;
		this.reverseUrlMapping = reverseUrlMapping;
	}

	public string LookupAlternateUri(string uriPath, SPUrlZone zone)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		return LookupAlternateUri(uriPath, zone, escape: false);
	}

	public string LookupAlternateUri(string uriPath, SPUrlZone zone, bool escape, bool isUnEscapeScope = false)
	{
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_0098: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		if (urlMapping == null || urlMapping.Count == 0 || reverseUrlMapping == null || reverseUrlMapping.Count == 0)
		{
			return uriPath;
		}
		if (!Uri.TryCreate(uriPath, UriKind.Absolute, out var result))
		{
			return uriPath;
		}
		string leftPart = result.GetLeftPart(UriPartial.Authority);
		string value;
		if ((int)zone == 0)
		{
			if (!reverseUrlMapping.TryGetValue(leftPart, out value))
			{
				return uriPath;
			}
		}
		else if (!urlMapping.TryGetValue(leftPart, out value))
		{
			return uriPath;
		}
		string components;
		if (isUnEscapeScope && ((object)zone).Equals((object)(SPUrlZone)0) && !escape)
		{
			components = result.GetComponents(UriComponents.PathAndQuery | UriComponents.Fragment, UriFormat.Unescaped);
			return value + components;
		}
		components = ((((object)zone).Equals((object)(SPUrlZone)0) || escape) ? result.GetComponents(UriComponents.PathAndQuery | UriComponents.Fragment, UriFormat.UriEscaped) : result.GetComponents(UriComponents.PathAndQuery | UriComponents.Fragment, UriFormat.Unescaped));
		return value + components;
	}
}
