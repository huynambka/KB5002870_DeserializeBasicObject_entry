using System;
using System.Globalization;
using System.Text;
using Microsoft.Office.Server.Diagnostics;

namespace Microsoft.Office.Server.Search.Connector.BDC.TopicPagesConnector;

internal class ConnectorUrlMapper
{
	public enum EntityType
	{
		TaxonomyRootWeb,
		TaxonomyWeb,
		TaxonomyTerm
	}

	internal const string URI_PARAMETER_ID = "searchtaxonomyid";

	internal const string URI_CONTENTDBID = "contentdbid";

	internal const string URI_SPOCONTENTDBID = "spodbid";

	internal const string URI_WEBID = "webid";

	internal const string URI_SITEID = "siteid";

	internal const string URI_HOSTHEADERNAME = "hostheader";

	internal const string URI_TAXONOMYWEB = "taxonomyweb";

	internal const string URI_TAXONOMYTERM = "taxonomyterm";

	internal const string URI_TAXONOMYROOTWEB = "taxonomyrootweb";

	internal const string TAXPROTOCOL = "topicpages";

	internal const string TAXPROTOCOLSECURE = "topicpagess";

	private const string UrlPathSeparatorString = "/";

	public static Uri GetAccessUri(string url, string entityName)
	{
		return new Uri(GetAccessUrl(url, entityName));
	}

	public static string GetAccessUrl(string url, string entityName)
	{
		PropertiesInUrl properties = new PropertiesInUrl();
		return GetAccessUrl(new Uri(url), entityName, properties);
	}

	public static string GetAccessUrl(string url, string entityName, PropertiesInUrl properties)
	{
		return GetAccessUrl(new Uri(url), entityName, properties);
	}

	public static string GetAccessUrl(Uri uri, string entityName, PropertiesInUrl properties)
	{
		if (string.IsNullOrEmpty(entityName))
		{
			throw new ArgumentException(entityName);
		}
		if (uri == null)
		{
			throw new ArgumentException(entityName);
		}
		string path = entityName.ToLower(CultureInfo.InvariantCulture);
		_ = (EntityType)Enum.Parse(typeof(EntityType), entityName, ignoreCase: true);
		string empty = string.Empty;
		_ = uri.Host;
		string empty2 = string.Empty;
		UriBuilder uriBuilder = new UriBuilder();
		StringBuilder sb = new StringBuilder();
		PropertiesInUrl propertiesInUrl = new PropertiesInUrl();
		empty2 = uri.Query;
		ULS.SendTraceTag(901457u, ULSCat.msoulscat_SEARCH_ConnectorFramework, ULSTraceLevel.Verbose, "GetAccessUrl : uri.Query is : {0} ", empty2);
		propertiesInUrl = PropertiesInUrl.ParsePropertiesInUrl(empty2);
		propertiesInUrl.Merge(properties);
		string relativeUrl = properties.RelativeUrl;
		if (string.IsNullOrEmpty(relativeUrl))
		{
			ULS.SendTraceTag(901458u, ULSCat.msoulscat_SEARCH_ConnectorFramework, ULSTraceLevel.Verbose, "GetAccessUrl : pathFromQueryString is empty so appending this : {0} ", empty2);
		}
		else
		{
			propertiesInUrl.RelativeUrl = properties.RelativeUrl;
			ULS.SendTraceTag(901459u, ULSCat.msoulscat_SEARCH_ConnectorFramework, ULSTraceLevel.Verbose, "GetAccessUrl : pathFromQueryString is : {0} ", relativeUrl);
		}
		propertiesInUrl.PopulateQueryString(ref sb);
		empty2 = sb.ToString();
		if (propertiesInUrl.ProtocolParameter != null)
		{
			uriBuilder.Scheme = propertiesInUrl.ProtocolParameter;
		}
		else
		{
			uriBuilder.Scheme = uri.Scheme;
		}
		uriBuilder.Host = uri.Host;
		uriBuilder.Port = uri.Port;
		uriBuilder.Path = path;
		uriBuilder.Query = empty2.TrimStart('?');
		Uri uri2 = uriBuilder.Uri;
		empty = uri2.ToString();
		ULS.SendTraceTag(901460u, ULSCat.msoulscat_SEARCH_ConnectorFramework, ULSTraceLevel.Verbose, "GetAccessUrl : Returning accessUrl : {0} ", empty);
		return empty;
	}

	public static string GetDisplayUrl(string url)
	{
		ULS.SendTraceTag(901461u, ULSCat.msoulscat_SEARCH_ConnectorFramework, ULSTraceLevel.Verbose, "Entering GetDisplayUrl : Input url : {0} ", url);
		EntityType entityType = EntityType.TaxonomyRootWeb;
		string empty = string.Empty;
		string empty2 = string.Empty;
		_ = string.Empty;
		_ = string.Empty;
		PropertiesInUrl properties = new PropertiesInUrl();
		Uri uri = new Uri(url);
		try
		{
			entityType = ParseUrl(url, out properties);
		}
		catch (ArgumentException)
		{
		}
		UriBuilder uriBuilder = new UriBuilder();
		if (uri.Scheme == "topicpages")
		{
			uriBuilder.Scheme = Uri.UriSchemeHttp;
		}
		else
		{
			uriBuilder.Scheme = Uri.UriSchemeHttps;
		}
		uriBuilder.Host = (string.IsNullOrEmpty(properties.HostHeaderName) ? uri.Host : properties.HostHeaderName);
		uriBuilder.Port = uri.Port;
		switch (entityType)
		{
		case EntityType.TaxonomyTerm:
			uriBuilder.Path = (string.IsNullOrEmpty(properties.RelativeUrl) ? empty2 : properties.RelativeUrl);
			break;
		case EntityType.TaxonomyWeb:
			uriBuilder.Path = empty2;
			if (properties != null && !string.IsNullOrEmpty(properties.SiteId) && !string.IsNullOrEmpty(properties.WebId))
			{
				uriBuilder.Path = ConcatUrls("/" + properties.SiteId, properties.WebId);
			}
			break;
		}
		Uri uri2 = uriBuilder.Uri;
		empty = uri2.ToString();
		ULS.SendTraceTag(901462u, ULSCat.msoulscat_SEARCH_ConnectorFramework, ULSTraceLevel.Verbose, "GetDisplayUrl : Returning displayUrl : {0} ", empty);
		return empty;
	}

	internal static EntityType ParseUrl(string url)
	{
		PropertiesInUrl properties;
		return ParseUrl(url, out properties);
	}

	internal static EntityType ParseUrl(string url, out PropertiesInUrl properties)
	{
		ULS.SendTraceTag(901463u, ULSCat.msoulscat_SEARCH_ConnectorFramework, ULSTraceLevel.Verbose, "ParseUrl : Entering. Input  url : {0} ", url);
		if (string.IsNullOrEmpty(url))
		{
			throw new ArgumentNullException(url);
		}
		properties = new PropertiesInUrl();
		Uri uri = new Uri(url);
		if (string.Compare(uri.Scheme, "topicpages", StringComparison.OrdinalIgnoreCase) != 0 && string.Compare(uri.Scheme, "topicpagess", StringComparison.OrdinalIgnoreCase) != 0)
		{
			throw new ArgumentException(url);
		}
		if (string.IsNullOrEmpty(uri.Query))
		{
			throw new ArgumentException(url);
		}
		properties = PropertiesInUrl.ParsePropertiesInUrl(uri.Query);
		string localPath = uri.LocalPath;
		string value = localPath.TrimStart('/');
		EntityType entityType = (EntityType)Enum.Parse(typeof(EntityType), value, ignoreCase: true);
		ULS.SendTraceTag(901464u, ULSCat.msoulscat_SEARCH_ConnectorFramework, ULSTraceLevel.Verbose, "ParseUrl : Leaving . Input  url : {0}, Type = {1} ", url, entityType.ToString());
		return entityType;
	}

	internal static string ConcatUrls(string firstPart, string secondPart)
	{
		if (firstPart.EndsWith("/", StringComparison.OrdinalIgnoreCase))
		{
			if (secondPart.StartsWith("/", StringComparison.OrdinalIgnoreCase))
			{
				firstPart = firstPart.TrimEnd("/".ToCharArray());
			}
			return firstPart + secondPart;
		}
		if (secondPart.StartsWith("/", StringComparison.OrdinalIgnoreCase))
		{
			return firstPart + secondPart;
		}
		return firstPart + "/" + secondPart;
	}
}
