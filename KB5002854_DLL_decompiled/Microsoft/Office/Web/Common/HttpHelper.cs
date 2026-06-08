using System;
using System.Globalization;
using System.Web;
using Microsoft.Office.ServiceInfrastructure.Runtime.EnvironmentAdapters;
using Microsoft.Office.ServiceInfrastructure.Runtime.Util;
using Microsoft.Office.Web.Common.Util;

namespace Microsoft.Office.Web.Common;

public static class HttpHelper
{
	public const string OfficeCorrelationIdHeaderName = "X-CorrelationId";

	private const string OfficeCorrelationIdHeaderNameDeprecated = "X-OfficeCorrelationId";

	private static string _staticContentQueryParameter;

	private static string _staticContentHost;

	public const string StaticContentHostOverrideContextKey = "StaticContentHost";

	public const string StaticContentHostOverrideValidHostExtension = "StaticContentValidHostExtension";

	public const string StaticContentHostOverrideShouldCheckHostExtension = "StaticContentHostShouldCheckHostExtension";

	public static string StaticContentQueryParameter
	{
		get
		{
			if (_staticContentQueryParameter == null)
			{
				if (Config.TryGetValue<string>("CacheControlNonce", out var value))
				{
					_staticContentQueryParameter = "?bn=" + OsiHttpUtility.UrlKeyValueEncode(value);
				}
				else if (Config.GetValue("StaticContentUseVersionQueryParameter", defaultValue: true))
				{
					_staticContentQueryParameter = "?bn=" + Config.ContentVersion;
				}
				else
				{
					_staticContentQueryParameter = "";
				}
			}
			return _staticContentQueryParameter;
		}
	}

	public static string GetStaticContentUrl(string relativePathToContent, bool includeFixedRelativePath, string appPrefixOverrideSetting = null, string sharedHostNameOverrideSetting = null)
	{
		if (string.IsNullOrEmpty(relativePathToContent))
		{
			return "";
		}
		string staticContentUrlPrefix = GetStaticContentUrlPrefix(includeFixedRelativePath, appPrefixOverrideSetting, sharedHostNameOverrideSetting);
		relativePathToContent = OsiHttpUtility.UrlPathEncode(relativePathToContent, allowHashParameter: false);
		if (string.IsNullOrEmpty(staticContentUrlPrefix))
		{
			return relativePathToContent + StaticContentQueryParameter;
		}
		if (relativePathToContent.StartsWith("/", StringComparison.OrdinalIgnoreCase))
		{
			relativePathToContent = relativePathToContent.Remove(0, 1);
		}
		return staticContentUrlPrefix + relativePathToContent + StaticContentQueryParameter;
	}

	public static string GetStaticContentUrl(string relativePathToContent)
	{
		return GetStaticContentUrl(relativePathToContent, includeFixedRelativePath: true);
	}

	public static string GetStaticContentUrlPrefix(bool includeFixedRelativePath, string appPrefixOverrideSetting = null, string sharedHostNameOverrideSetting = null)
	{
		string text = null;
		string value = ".com";
		bool flag = true;
		if (HttpContext.Current != null)
		{
			if (HttpContext.Current.Items.Contains("StaticContentHost"))
			{
				text = HttpContext.Current.Items["StaticContentHost"] as string;
			}
			if (HttpContext.Current.Items.Contains("StaticContentValidHostExtension"))
			{
				value = HttpContext.Current.Items["StaticContentValidHostExtension"] as string;
			}
			if (HttpContext.Current.Items.Contains("StaticContentHostShouldCheckHostExtension"))
			{
				flag = Convert.ToBoolean(HttpContext.Current.Items["StaticContentHostShouldCheckHostExtension"]);
			}
		}
		if (text == null)
		{
			if (_staticContentHost == null)
			{
				_staticContentHost = Config.GetClusterSpecificValueWithFallback("StaticContentHost", string.Empty);
			}
			text = _staticContentHost;
		}
		if (string.IsNullOrEmpty(text))
		{
			return "";
		}
		string format = text;
		int num = Config.GetValue("StaticContentPort", 0);
		string scheme = Uri.UriSchemeHttp;
		string text2 = "";
		if (HttpContext.Current != null)
		{
			scheme = GetRequestHttpScheme(HttpContext.Current.Request);
			if (num == 0)
			{
				num = (IsRequestSsl(HttpContext.Current.Request) ? 443 : 80);
			}
			text2 = GetCurrentBrowserPageUri(HttpContext.Current).Host;
			if (flag && !text2.EndsWith(value, StringComparison.OrdinalIgnoreCase))
			{
				format = "{0}";
			}
		}
		else if (num == 0)
		{
			num = 80;
		}
		string text3 = string.Empty;
		if (!string.IsNullOrEmpty(appPrefixOverrideSetting))
		{
			text3 = Config.GetClusterSpecificValueWithFallback(appPrefixOverrideSetting, string.Empty);
		}
		string text4 = (string.IsNullOrEmpty(text3) ? HostEnvironment.HttpHelperAdapter.GetDefaultIisApplicationRoot() : text3);
		string text5 = string.Empty;
		if (includeFixedRelativePath)
		{
			text5 = Config.GetClusterSpecificValueWithFallback("StaticContentPath", string.Empty);
			if (!string.IsNullOrEmpty(text5) && text4 != null)
			{
				text5 = string.Format(CultureInfo.InvariantCulture, text5, new object[2]
				{
					Config.ContentVersion,
					text4
				});
			}
		}
		return new UriBuilder(scheme, string.Format(CultureInfo.InvariantCulture, format, new object[1] { HostEnvironment.HttpHelperAdapter.GetStaticContentHost(text2, sharedHostNameOverrideSetting) }), num, text5).ToString();
	}

	public static string GetStaticContentUrlPrefix()
	{
		return GetStaticContentUrlPrefix(includeFixedRelativePath: true, HostEnvironment.HttpHelperAdapter.GetDefaultIisApplicationRoot());
	}

	public static string UpdateHostWithDogfood(string host, bool sendToDogfood)
	{
		return HostEnvironment.HttpHelperAdapter.UpdateHostWithDogfood(host, sendToDogfood);
	}

	public static string UpdateHostWithCluster(string host, string cluster)
	{
		return HostEnvironment.HttpHelperAdapter.UpdateHostWithCluster(host, cluster);
	}

	public static bool IsUrlClusterSpecified(Uri uri)
	{
		return HostEnvironment.HttpHelperAdapter.IsUrlClusterSpecified(uri);
	}

	public static bool IsUrlClusterSpecified(Uri uri, string cluster)
	{
		return HostEnvironment.HttpHelperAdapter.IsUrlClusterSpecified(uri, cluster);
	}

	public static string GetUrlCluster(Uri uri)
	{
		return HostEnvironment.HttpHelperAdapter.GetUrlCluster(uri);
	}

	public static bool IsClusterRedirectionEnabled(string cluster)
	{
		return HostEnvironment.HttpHelperAdapter.IsClusterRedirectionEnabled(cluster);
	}

	public static bool IsRequestSsl(HttpRequest httpRequest)
	{
		return IsRequestSsl(new HttpRequestWrapper(httpRequest));
	}

	public static bool IsRequestSsl(HttpRequestBase httpRequest)
	{
		Log.ShipAssertTag(4563596u, (LogCategory)686, httpRequest != null, "No http request context was given.");
		return HostEnvironment.HttpHelperAdapter.IsRequestSsl(httpRequest);
	}

	public static string GetRequestHttpScheme(HttpRequest httpRequest)
	{
		Log.ShipAssertTag(4563597u, (LogCategory)686, httpRequest != null, "No http request context was given.");
		if (!IsRequestSsl(httpRequest))
		{
			return Uri.UriSchemeHttp;
		}
		return Uri.UriSchemeHttps;
	}

	public static Uri GetCurrentBrowserPageUri(HttpContext currentHttpContext)
	{
		return GetCurrentBrowserPageUri(new HttpContextWrapper(currentHttpContext));
	}

	public static Uri GetCurrentBrowserPageUri(HttpContextBase currentHttpContext)
	{
		return HostEnvironment.HttpHelperAdapter.GetCurrentBrowserPageUri(currentHttpContext);
	}

	public static Uri GetCurrentRoleInstanceEndpointUri(string endpoint)
	{
		return HostEnvironment.HttpHelperAdapter.GetCurrentRoleInstanceEndpointUri(endpoint);
	}

	public static void AppendOfficeHeaders(HttpContext context)
	{
		if (context == null)
		{
			return;
		}
		if (!string.IsNullOrEmpty(ServiceInstanceFinder.MachineId))
		{
			Log.TraceTag(4563598u, (LogCategory)686, Log.Level.Verbose, "Adding header [X-OfficeFE = {0}]", ServiceInstanceFinder.MachineId);
			context.Response.AppendHeader("X-OfficeFE", ServiceInstanceFinder.MachineId);
			Log.TraceTag(4563599u, (LogCategory)686, Log.Level.Verbose, "Adding header [X-OfficeVersion = {0}]", Config.BuildVersion);
			context.Response.AppendHeader("X-OfficeVersion", Config.BuildVersion);
			if (!string.IsNullOrEmpty(ServiceInstanceFinder.MachineCluster))
			{
				Log.TraceTag(4563600u, (LogCategory)686, Log.Level.Verbose, "Adding header [X-OfficeCluster = {0}]", ServiceInstanceFinder.MachineCluster);
				context.Response.AppendHeader("X-OfficeCluster", ServiceInstanceFinder.MachineCluster);
			}
		}
		else
		{
			Log.TraceTag(4563601u, (LogCategory)686, Log.Level.Error, "ServiceInstanceFinder reported an empty MachineID!");
		}
	}

	public static bool TryGetHttpRequest(out HttpRequest request)
	{
		request = null;
		try
		{
			request = HttpContext.Current.Request;
			return true;
		}
		catch (Exception e)
		{
			if (e.IsFatal())
			{
				throw;
			}
			return false;
		}
	}

	public static bool TryGetHttpRequest(HttpApplication context, out HttpRequest request)
	{
		request = null;
		try
		{
			request = context.Request;
			return true;
		}
		catch (Exception e)
		{
			if (e.IsFatal())
			{
				throw;
			}
			return false;
		}
	}

	public static string ConvertUriToHttpsIfNeeded(string uri, HttpContext currentHttpContext)
	{
		try
		{
			UriBuilder uriBuilder = new UriBuilder(uri);
			if (IsRequestSsl(currentHttpContext.Request) && uriBuilder.Scheme != Uri.UriSchemeHttps)
			{
				uriBuilder.Scheme = Uri.UriSchemeHttps;
				uriBuilder.Port = -1;
			}
			return uriBuilder.Uri.ToString();
		}
		catch (ArgumentNullException ex)
		{
			Log.TraceTag(4563602u, (LogCategory)389, Log.Level.Warning, ex.Message);
			return uri;
		}
		catch (UriFormatException ex2)
		{
			Log.TraceTag(4563603u, (LogCategory)389, Log.Level.Warning, ex2.Message);
			return uri;
		}
	}

	public static bool TryGetCorrelationIdFromRequestHeader(HttpRequest request, out Guid correlationId)
	{
		correlationId = Guid.Empty;
		if (TryGetCorrelationIdFromRequestHeader(request, "X-CorrelationId", out correlationId))
		{
			return true;
		}
		if (TryGetCorrelationIdFromRequestHeader(request, "X-OfficeCorrelationId", out correlationId))
		{
			return true;
		}
		Log.TraceTag(18642771u, (LogCategory)385, Log.Level.Spam, "Request did not contain correlation id.  Request URI: {0}", request.Url);
		return false;
	}

	private static bool TryGetCorrelationIdFromRequestHeader(HttpRequest request, string correlationIdHeaderName, out Guid correlationId)
	{
		correlationId = Guid.Empty;
		string text = null;
		try
		{
			text = request.Headers[correlationIdHeaderName];
			if (!string.IsNullOrWhiteSpace(text))
			{
				Log.TraceTag(18642772u, (LogCategory)385, Log.Level.Spam, "Request contained correlation id [{0}] in header [{1}]", text, correlationIdHeaderName);
				return Guid.TryParse(text, out correlationId);
			}
		}
		catch (Exception ex)
		{
			Log.TraceTag(18642773u, (LogCategory)385, Log.Level.Error, "Exception encoutnered attempting to retrieve Correlation Id from request header '{0}'.  {1}", correlationIdHeaderName, ex);
			if (ex.IsFatal())
			{
				throw;
			}
		}
		return false;
	}
}
