using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.Diagnostics;
using System.Globalization;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Security;
using System.ServiceModel.Web;
using System.Text;
using System.Threading;
using System.Web;
using System.Xml;
using Microsoft.Office.Server.Security;

namespace Microsoft.SharePoint.Client;

internal static class Utility
{
	private const string CollectionTypePrefix = "Collection(";

	private const string CollectionTypeSuffix = ")";

	internal const string AjaxLoadQueryString = "AjaxDelta";

	internal const string IsStartPlt1QueryString = "isStartPlt1";

	internal const string SharePointAjaxDelta = "SharePointAjaxDelta";

	internal const string SharePointAjaxDeltaEq = "SharePointAjaxDelta=";

	public static bool IsNullValue(XmlNode xn)
	{
		if (xn.NodeType == XmlNodeType.Element)
		{
			XmlAttribute xmlAttribute = xn.Attributes["Type"];
			if (xmlAttribute != null && string.Compare(xmlAttribute.Value, "Null", StringComparison.OrdinalIgnoreCase) == 0)
			{
				return true;
			}
		}
		return false;
	}

	internal static Assembly LoadAssembly(string assemblyName)
	{
		Assembly assembly = null;
		Microsoft.Office.Server.Security.SecurityContext.RunAsProcess(delegate
		{
			assembly = Assembly.Load(assemblyName);
		});
		return assembly;
	}

	public static XmlElement GetChildElement(XmlElement xe, int i)
	{
		if (xe == null)
		{
			return null;
		}
		int num = -1;
		for (int j = 0; j < xe.ChildNodes.Count; j++)
		{
			if (xe.ChildNodes[j].NodeType == XmlNodeType.Element)
			{
				num++;
				if (num == i)
				{
					return (XmlElement)xe.ChildNodes[j];
				}
			}
		}
		return null;
	}

	internal static void SetIsClientQuery(HttpContext context)
	{
		context.Items[typeof(ClientRequestService)] = true;
	}

	internal static bool IsClientQuery(HttpContext context)
	{
		if (context == null)
		{
			throw new ArgumentNullException("context");
		}
		if (context.Items != null && context.Items[typeof(ClientRequestService)] != null)
		{
			return true;
		}
		return false;
	}

	internal static string GetAttributeValue(XmlNode node, string attrName)
	{
		if (node == null)
		{
			throw new ClientServiceException(Resources.GetString("ClientRequestInvalidRequestGenericError"));
		}
		XmlAttribute xmlAttribute = node.Attributes[attrName];
		if (xmlAttribute == null)
		{
			throw new ClientServiceException(Resources.GetString("ClientRequestInvalidRequestGenericError"));
		}
		return xmlAttribute.Value;
	}

	internal static bool IsBooleanValueTrue(string value)
	{
		switch (value)
		{
		case "true":
		case "1":
			return true;
		case "false":
		case "0":
			return false;
		default:
			throw new ArgumentOutOfRangeException("value");
		}
	}

	internal static bool ShouldForceAuthentication(HttpContext httpContext)
	{
		return httpContext != null && string.Compare(httpContext.Request.Headers["X-RequestForceAuthentication"], "true", StringComparison.OrdinalIgnoreCase) == 0 && (httpContext.User == null || httpContext.User.Identity == null || !httpContext.User.Identity.IsAuthenticated);
	}

	internal static ArgumentException GetArgumentException(string argumentName)
	{
		return new ArgumentException(Resources.GetString("ArgumentExceptionText", argumentName));
	}

	internal static ArgumentNullException GetArgumentNullException(string argumentName)
	{
		return new ArgumentNullException(Resources.GetString("ArgumentNullExceptionText", argumentName));
	}

	internal static string GetUniqueODataId()
	{
		return Guid.NewGuid().ToString("D");
	}

	internal static Uri AppendRelativeUrl(Uri path, string relativeUrl)
	{
		if (path == null)
		{
			return new Uri(relativeUrl, UriKind.Relative);
		}
		string text = path.ToString();
		if (!text.EndsWith("/", StringComparison.Ordinal))
		{
			text += "/";
		}
		text += relativeUrl;
		return new Uri(text, path.IsAbsoluteUri ? UriKind.Absolute : UriKind.Relative);
	}

	internal static bool IsStringKeyDictionary(Type type)
	{
		Type valueType;
		return IsStringKeyDictionary(type, out valueType);
	}

	internal static bool IsStringKeyDictionary(Type type, out Type valueType)
	{
		valueType = null;
		if (type.IsGenericType && !type.ContainsGenericParameters)
		{
			Type genericTypeDefinition = type.GetGenericTypeDefinition();
			if (genericTypeDefinition == typeof(Dictionary<, >) || genericTypeDefinition == typeof(IDictionary<, >))
			{
				Type[] genericArguments = type.GetGenericArguments();
				if (genericArguments.Length == 2 && genericArguments[0] == typeof(string))
				{
					valueType = genericArguments[1];
					return true;
				}
			}
		}
		return false;
	}

	private static T GenericGetDefaultValue<T>()
	{
		return default(T);
	}

	internal static object GetDefaultValue(Type type)
	{
		MethodInfo method = typeof(Utility).GetMethod("GenericGetDefaultValue", BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic);
		MethodInfo methodInfo = method.MakeGenericMethod(type);
		return methodInfo.Invoke(null, null);
	}

	internal static Type GetTypeFromTypeOrTypeIdAttribute(XmlElement xe, ClientServiceHost serviceHost)
	{
		if (xe == null)
		{
			throw new ArgumentNullException("xe");
		}
		if (serviceHost == null)
		{
			throw new ArgumentNullException("serviceHost");
		}
		XmlAttribute xmlAttribute = xe.Attributes["Type"];
		Type type = null;
		if (xmlAttribute != null)
		{
			switch (xmlAttribute.Value)
			{
			case "Boolean":
				type = typeof(bool);
				break;
			case "Byte":
				type = typeof(byte);
				break;
			case "SByte":
				type = typeof(sbyte);
				break;
			case "Char":
				type = typeof(char);
				break;
			case "Int16":
				type = typeof(short);
				break;
			case "UInt16":
				type = typeof(ushort);
				break;
			case "Int32":
				type = typeof(int);
				break;
			case "UInt32":
				type = typeof(uint);
				break;
			case "Int64":
				type = typeof(long);
				break;
			case "UInt64":
				type = typeof(ulong);
				break;
			case "DateTime":
				type = typeof(DateTime);
				break;
			case "Single":
				type = typeof(float);
				break;
			case "Double":
				type = typeof(double);
				break;
			case "String":
				type = typeof(string);
				break;
			case "Decimal":
				type = typeof(decimal);
				break;
			case "TimeSpan":
				type = typeof(TimeSpan);
				break;
			default:
				serviceHost.SendTraceTag(1855683u, TraceLevel.Error, "Unknown type {0}", xmlAttribute.Value);
				throw new InvalidClientQueryException();
			}
		}
		else
		{
			string attributeValue = GetAttributeValue(xe, "TypeId");
			type = ProxyMap.GetServerTypeFromTypeId(new Guid(attributeValue), serviceHost);
		}
		if (type == null)
		{
			serviceHost.SendTraceTag(1855684u, TraceLevel.Error, "Cannot find type for expression {0}", xe.OuterXml);
			throw new InvalidClientQueryException();
		}
		return type;
	}

	internal static Uri GetCurrentRestUri(ProxyContext proxyContext, NameValueCollection overrideQueryStrings)
	{
		if (proxyContext == null)
		{
			throw new ArgumentNullException("proxyContext");
		}
		if (!(proxyContext.RequestProcessor is RESTfulRequestProcessor rESTfulRequestProcessor))
		{
			throw new InvalidOperationException();
		}
		Uri serviceBaseUriWithPathPartition = proxyContext.ServiceHost.ServiceBaseUriWithPathPartition;
		serviceBaseUriWithPathPartition = new Uri(serviceBaseUriWithPathPartition, rESTfulRequestProcessor.RequestPath);
		UriBuilder uriBuilder = new UriBuilder(serviceBaseUriWithPathPartition);
		StringBuilder stringBuilder = new StringBuilder();
		if (overrideQueryStrings != null)
		{
			foreach (string key in overrideQueryStrings.Keys)
			{
				if (stringBuilder.Length > 0)
				{
					stringBuilder.Append("&");
				}
				stringBuilder.AppendFormat(CultureInfo.InvariantCulture, "{0}={1}", new object[2]
				{
					HttpUtility.UrlEncode(key),
					HttpUtility.UrlEncode(overrideQueryStrings[key])
				});
			}
		}
		foreach (string key2 in rESTfulRequestProcessor.RequestQueryStrings.Keys)
		{
			if (overrideQueryStrings == null || overrideQueryStrings[key2] == null)
			{
				if (stringBuilder.Length > 0)
				{
					stringBuilder.Append("&");
				}
				stringBuilder.AppendFormat(CultureInfo.InvariantCulture, "{0}={1}", new object[2]
				{
					HttpUtility.UrlEncode(key2),
					HttpUtility.UrlEncode(rESTfulRequestProcessor.RequestQueryStrings[key2])
				});
			}
		}
		uriBuilder.Query = stringBuilder.ToString();
		return uriBuilder.Uri;
	}

	internal static string GetMonitoredScopeName(Type type, string memberName)
	{
		string text = "." + memberName;
		if (type != null)
		{
			text = type.FullName + text;
		}
		return text;
	}

	internal static string GetCollectionTypeName(string elementTypName)
	{
		return "Collection(" + elementTypName + ")";
	}

	internal static bool TryGetCollectionElementTypeName(string typeName, out string elementTypeName)
	{
		if (typeName.StartsWith("Collection(", StringComparison.Ordinal) && typeName.EndsWith(")", StringComparison.Ordinal))
		{
			elementTypeName = typeName.Substring("Collection(".Length, typeName.Length - "Collection(".Length - ")".Length);
			return true;
		}
		elementTypeName = null;
		return false;
	}

	internal static bool IsCollectionTypeName(string typeName)
	{
		if (typeName.StartsWith("Collection(", StringComparison.Ordinal) && typeName.EndsWith(")", StringComparison.Ordinal))
		{
			return true;
		}
		return false;
	}

	internal static void SplitName(string fullName, out string namespaceName, out string name)
	{
		int num = fullName.LastIndexOf('.');
		if (num > 0)
		{
			namespaceName = fullName.Substring(0, num);
			name = fullName.Substring(num + 1);
		}
		else
		{
			namespaceName = "";
			name = fullName;
		}
	}

	internal static DateTime GetExecutionTimeout(ClientServiceHost serviceHost)
	{
		DateTime utcNow = DateTime.UtcNow;
		if (Debugger.IsAttached)
		{
			return utcNow.AddYears(1);
		}
		return utcNow.AddSeconds(serviceHost.ExecutionTimeout.TotalSeconds);
	}

	internal static void ThrowIfTimeout(ClientServiceHost serviceHost, DateTime dtTimeout)
	{
		DateTime utcNow = DateTime.UtcNow;
		if (utcNow > dtTimeout)
		{
			if ((serviceHost.AggregatedResourceUsageHints & ResourceUsageHints.LongOperation) == 0)
			{
				serviceHost.SendTraceTag(6305938u, TraceLevel.Error, "The request execution too long.");
				throw new ClientServiceTimeoutException();
			}
			serviceHost.SendTraceTag(6305939u, TraceLevel.Warning, "The request involves long operation. Don't return execution timeout exception.");
		}
	}

	internal static string AddCorrelationIdToObjectId(string identity, string correlationId)
	{
		if (string.IsNullOrWhiteSpace(identity) || string.IsNullOrWhiteSpace(correlationId))
		{
			return identity;
		}
		if (correlationId.IndexOf('|') >= 0)
		{
			throw new ArgumentException(string.Format(CultureInfo.InvariantCulture, "Input parameter correlationId has '0' charcter in it.", new object[1] { '|' }));
		}
		return string.Format(CultureInfo.InvariantCulture, "{0}{1}{2}", new object[3] { correlationId, '|', identity });
	}

	internal static void LightupJsonLightWriter(ProxyContext proxyContext, RESTfulODataItem item, string expectedTypeName, string elementTypeFullName, string entitySetFullName)
	{
		item.SerializationInfo = new RESTfulODataFeedAndEntrySerializationInfo();
		item.SerializationInfo.NavigationSourceEntityTypeName = elementTypeFullName;
		item.SerializationInfo.NavigationSourceName = entitySetFullName;
		item.SerializationInfo.ExpectedTypeName = ((expectedTypeName != null) ? expectedTypeName : elementTypeFullName);
	}

	internal static DateTime ConvertDateTimeOffsetToDateTime(DateTimeOffset dateTime)
	{
		return dateTime.UtcDateTime;
	}

	internal static long? GetWebOperationContextIncomingRequestContentLength(ClientServiceHost serviceHost)
	{
		long? result = null;
		try
		{
			result = WebOperationContext.Current.IncomingRequest.ContentLength;
			return result;
		}
		catch (Exception ex)
		{
			serviceHost.SendTraceTag(6563970u, TraceLevel.Warning, "Error when retrieve ContentLength: {0}", ex.ToString());
			if (FIsFatalException(ex))
			{
				throw;
			}
		}
		return result;
	}

	internal static string GetWebOperationContextIncomingRequestQueryPath()
	{
		Collection<string> wildcardPathSegments = WebOperationContext.Current.IncomingRequest.UriTemplateMatch.WildcardPathSegments;
		StringBuilder stringBuilder = new StringBuilder();
		if (wildcardPathSegments != null)
		{
			for (int i = 0; i < wildcardPathSegments.Count; i++)
			{
				if (i != 0)
				{
					stringBuilder.Append('/');
				}
				stringBuilder.Append(wildcardPathSegments[i]);
			}
		}
		return stringBuilder.ToString();
	}

	internal static bool IsRESTfulMethodAllowed(MethodInformation method)
	{
		return IsRESTfulMethodAllowed(method, intrinsicOverride: false);
	}

	internal static bool IsRESTfulMethodAllowed(MethodInformation method, bool intrinsicOverride)
	{
		if (method == null)
		{
			throw new ArgumentNullException("method");
		}
		if ((method.ClientLibraryTargets & ClientLibraryTargets.RESTful) != ClientLibraryTargets.None)
		{
			return true;
		}
		if ((method.IsStatic || intrinsicOverride) && (method.ClientLibraryTargets & ClientLibraryTargets.IntrinsicRESTful) != ClientLibraryTargets.None)
		{
			return true;
		}
		return false;
	}

	internal static bool RenderDeltaInternal(HttpContext ctx)
	{
		if (ctx != null)
		{
			string text = ctx.Request.Headers["Pragma"];
			if (text != null && text.Contains("SharePointAjaxDelta="))
			{
				return true;
			}
			string text2 = ctx.Request.Headers["X-Sharepoint"];
			if (text2 != null && text2.Contains("SharePointAjaxDelta="))
			{
				return true;
			}
			if ("POST" == ctx.Request.HttpMethod)
			{
				string text3 = ctx.Request.Form["AjaxDelta"];
				if (!string.IsNullOrEmpty(text3))
				{
					return text3.Trim() == "1";
				}
				return false;
			}
		}
		return false;
	}

	[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.UnsupportedExternalType)]
	public static bool IsInitialContentForStartPage(HttpContext ctx, bool requireIsDelta)
	{
		if (ctx != null && !string.IsNullOrEmpty(ctx.Request.QueryString["isStartPlt1"]))
		{
			if (requireIsDelta)
			{
				return RenderDeltaInternal(ctx);
			}
			return true;
		}
		return false;
	}

	internal static void SetBrowserCacheHeaders(HttpContext context)
	{
		if (context != null && context.Response != null)
		{
			HttpCachePolicy cache = context.Response.Cache;
			cache.SetCacheability(HttpCacheability.ServerAndPrivate);
			cache.SetLastModified(context.Timestamp);
			cache.SetExpires(context.Timestamp.AddDays(-15.0));
			cache.SetMaxAge(IsInitialContentForStartPage(HttpContext.Current, requireIsDelta: true) ? TimeSpan.FromSeconds(30.0) : TimeSpan.Zero);
			cache.SetOmitVaryStar(omit: true);
		}
	}

	[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.PerSpec)]
	public static bool FIsFatalException(Exception e)
	{
		if (!FIsProcessCriticalException(e) && !(e is BadImageFormatException))
		{
			return e is MissingMethodException;
		}
		return true;
	}

	[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.PerSpec)]
	public static bool FIsProcessCriticalException(Exception ex)
	{
		if (!(ex is AccessViolationException) && !(ex is AppDomainUnloadedException) && !(ex is OutOfMemoryException) && !(ex is StackOverflowException) && !(ex is SecurityException) && !(ex is SEHException))
		{
			return ex is ThreadAbortException;
		}
		return true;
	}

	public static long ConvertDateTimeToJavaScriptTimeStamp(DateTime dt)
	{
		DateTime value = new DateTime(1970, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc);
		return (long)dt.ToUniversalTime().Subtract(value).TotalMilliseconds;
	}

	internal static string GetDateTimeString(DateTime? date)
	{
		if (!date.HasValue)
		{
			return "null";
		}
		return GetDateTimeString(date.Value);
	}

	internal static string GetDateTimeString(DateTime date)
	{
		try
		{
			return date.ToString("yyyy-MM-dd HH:mm:ss", CultureInfo.InvariantCulture);
		}
		catch (Exception)
		{
			try
			{
				return date.ToString(CultureInfo.InvariantCulture);
			}
			catch (Exception)
			{
				return "N/A";
			}
		}
	}
}
