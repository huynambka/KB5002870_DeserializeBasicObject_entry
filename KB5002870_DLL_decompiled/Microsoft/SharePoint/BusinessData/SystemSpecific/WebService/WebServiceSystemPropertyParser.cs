using System;
using System.Globalization;
using System.IO;
using System.Net;
using System.Reflection;
using System.Web.Services.Protocols;
using Microsoft.BusinessData;
using Microsoft.BusinessData.Infrastructure.Collections;
using Microsoft.BusinessData.MetadataModel;
using Microsoft.BusinessData.MetadataModel.Collections;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.BusinessData.SystemSpecific.WebService;

internal static class WebServiceSystemPropertyParser
{
	internal static WebProxy GetWebProxy(INamedPropertyDictionary lobSystemInstanceProperties)
	{
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		if (lobSystemInstanceProperties == null)
		{
			throw new ArgumentNullException("lobSystemInstanceProperties");
		}
		WebProxy result = null;
		if (((IReadOnlyDictionary<string, object>)(object)lobSystemInstanceProperties).ContainsKey("WebProxyServerConfiguration"))
		{
			string text = ((IReadOnlyDictionary<string, object>)(object)lobSystemInstanceProperties)["WebProxyServerConfiguration"] as string;
			WebProxy webProxy = ((text == null) ? (((IReadOnlyDictionary<string, object>)(object)lobSystemInstanceProperties)["WebProxyServerConfiguration"] as WebProxy) : null);
			if (!string.IsNullOrEmpty(text))
			{
				result = new WebProxy(text.Trim());
			}
			else
			{
				if (webProxy == null)
				{
					throw new InvalidMetadataPropertyException(string.Format(CultureInfo.InvariantCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Exception_WebServiceSystemPropertyParser_cs0"), new object[2] { "WebProxyServerConfiguration", text }));
				}
				result = webProxy;
			}
		}
		return result;
	}

	internal static HttpAuthenticationMode GetHttpAuthenticationMode(INamedPropertyDictionary metadataObjectProperties, string authenticationModePropertyName)
	{
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		if (metadataObjectProperties == null)
		{
			throw new ArgumentNullException("metadataObjectProperties");
		}
		HttpAuthenticationMode httpAuthenticationMode = HttpAuthenticationMode.PassThrough;
		if (((IReadOnlyDictionary<string, object>)(object)metadataObjectProperties).ContainsKey(authenticationModePropertyName))
		{
			string text = ((IReadOnlyDictionary<string, object>)(object)metadataObjectProperties)[authenticationModePropertyName] as string;
			if (string.IsNullOrEmpty(text))
			{
				throw new InvalidMetadataPropertyException(string.Format(CultureInfo.InvariantCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Exception_WebServiceSystemPropertyParser_cs1"), new object[2]
				{
					authenticationModePropertyName,
					((IReadOnlyDictionary<string, object>)(object)metadataObjectProperties)[authenticationModePropertyName]
				}));
			}
			httpAuthenticationMode = (HttpAuthenticationMode)Enum.Parse(typeof(HttpAuthenticationMode), text.Trim());
		}
		ULS.SendTraceTag(1651127090u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Monitorable, "Chose {0} auth mode", httpAuthenticationMode);
		return httpAuthenticationMode;
	}

	internal static string GetWebServiceProxyNamespace(INamedPropertyDictionary lobSystemProperties)
	{
		//IL_0093: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		if (lobSystemProperties == null)
		{
			throw new ArgumentNullException("lobSystemProperties");
		}
		if (((IReadOnlyDictionary<string, object>)(object)lobSystemProperties).ContainsKey("WebServiceProxyNamespace"))
		{
			string text = ((IReadOnlyDictionary<string, object>)(object)lobSystemProperties)["WebServiceProxyNamespace"] as string;
			if (!string.IsNullOrEmpty(text))
			{
				return text.Trim();
			}
			throw new InvalidMetadataPropertyException(string.Format(CultureInfo.InvariantCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Exception_WebServiceSystemPropertyParser_cs2"), new object[1] { "WebServiceProxyNamespace" }));
		}
		throw new MissingMetadataPropertyException(string.Format(CultureInfo.InvariantCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Exception_WebServiceSystemPropertyParser_cs3"), new object[1] { "WebServiceProxyNamespace" }));
	}

	internal static string GetWebServiceProxyProtocol(INamedPropertyDictionary lobSystemProperties)
	{
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		if (lobSystemProperties == null)
		{
			throw new ArgumentNullException("lobSystemProperties");
		}
		string result = "SOAP";
		if (((IReadOnlyDictionary<string, object>)(object)lobSystemProperties).ContainsKey("WebServiceProxyProtocol"))
		{
			result = ((IReadOnlyDictionary<string, object>)(object)lobSystemProperties)["WebServiceProxyProtocol"] as string;
			if (string.IsNullOrEmpty(result))
			{
				throw new InvalidMetadataPropertyException(string.Format(CultureInfo.InvariantCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Exception_WebServiceSystemPropertyParser_cs2"), new object[1] { "WebServiceProxyProtocol" }));
			}
			result = result.Trim();
		}
		return result;
	}

	internal static Uri GetUri(INamedPropertyDictionary metadataObjectProperties, string uriPropertyName)
	{
		//IL_0109: Unknown result type (might be due to invalid IL or missing references)
		//IL_016a: Unknown result type (might be due to invalid IL or missing references)
		//IL_013c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cf: Unknown result type (might be due to invalid IL or missing references)
		if (metadataObjectProperties == null)
		{
			throw new ArgumentNullException("metadataObjectProperties");
		}
		Uri uri = null;
		if (((IReadOnlyDictionary<string, object>)(object)metadataObjectProperties).ContainsKey(uriPropertyName))
		{
			string text = ((IReadOnlyDictionary<string, object>)(object)metadataObjectProperties)[uriPropertyName] as string;
			if (!string.IsNullOrEmpty(text))
			{
				try
				{
					uri = new Uri(text.Trim());
					string text2 = uri.Scheme.ToLowerInvariant();
					if (text2 != Uri.UriSchemeHttp && text2 != Uri.UriSchemeHttps && !SPFarm.Local.ContainsGenericAllowedListValue(SPFarm.AdditionalValidBCSEndpointUriSchemes, text2))
					{
						ULS.SendTraceTag(504226143u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.High, "Invalid URI Scheme found for Property: {0} having value as: {1}, Can allowlist additional schemes in AdditionalValidBCSEndpointUriSchemes via SPFarm.Local.AddGenericAllowedListValue.", uriPropertyName, text);
						throw new InvalidMetadataPropertyException(string.Format(CultureInfo.InvariantCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Exception_WebServiceSystemPropertyParser_cs4"), new object[2] { uriPropertyName, text }));
					}
				}
				catch (UriFormatException ex)
				{
					throw new InvalidMetadataPropertyException(string.Format(CultureInfo.InvariantCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Exception_WebServiceSystemPropertyParser_cs4"), new object[2] { uriPropertyName, text }), (Exception)ex);
				}
				return uri;
			}
			throw new InvalidMetadataPropertyException(string.Format(CultureInfo.InvariantCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Exception_WebServiceSystemPropertyParser_cs1"), new object[2] { uriPropertyName, text }));
		}
		throw new MissingMetadataPropertyException(string.Format(CultureInfo.InvariantCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Exception_WebServiceSystemPropertyParser_cs5"), new object[1] { uriPropertyName }));
	}

	internal static Type GetWebServicePortProxyType(INamedPropertyDictionary properties, Assembly proxyAssembly)
	{
		return GetWebServiceProxyTypeInternal("WebServicePortProxyType", properties, proxyAssembly);
	}

	internal static Type GetWebServiceProxyType(INamedPropertyDictionary properties)
	{
		return GetWebServiceProxyTypeInternal("WebServiceProxyType", properties, null);
	}

	private static Type GetWebServiceProxyTypeInternal(string proxyTypePropertyName, INamedPropertyDictionary lobSystemProperties, Assembly assembly)
	{
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0117: Unknown result type (might be due to invalid IL or missing references)
		//IL_0194: Unknown result type (might be due to invalid IL or missing references)
		//IL_0157: Unknown result type (might be due to invalid IL or missing references)
		if (lobSystemProperties == null)
		{
			throw new ArgumentNullException("lobSystemProperties");
		}
		string text = null;
		Type type = null;
		if (((IReadOnlyDictionary<string, object>)(object)lobSystemProperties).ContainsKey(proxyTypePropertyName))
		{
			if (!(((IReadOnlyDictionary<string, object>)(object)lobSystemProperties)[proxyTypePropertyName] is string text2))
			{
				throw new InvalidMetadataPropertyException(string.Format(CultureInfo.InvariantCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Exception_WebServiceSystemPropertyParser_cs7"), new object[2]
				{
					"WebServiceProxyType",
					((IReadOnlyDictionary<string, object>)(object)lobSystemProperties)[proxyTypePropertyName]
				}));
			}
			text = text2.Trim();
			try
			{
				type = ((!(assembly == null)) ? assembly.GetType(text, throwOnError: true) : Type.GetType(text, throwOnError: true));
			}
			catch (TypeLoadException ex)
			{
				throw new InvalidMetadataPropertyException(string.Format(CultureInfo.InvariantCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Exception_WebServiceSystemPropertyParser_cs6"), new object[1] { text }), (Exception)ex);
			}
			catch (FileNotFoundException ex2)
			{
				throw new InvalidMetadataPropertyException(string.Format(CultureInfo.InvariantCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Exception_WebServiceSystemPropertyParser_cs6"), new object[1] { text }), (Exception)ex2);
			}
			catch (FileLoadException ex3)
			{
				throw new InvalidMetadataPropertyException(string.Format(CultureInfo.InvariantCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Exception_WebServiceSystemPropertyParser_cs6"), new object[1] { text }), (Exception)ex3);
			}
			catch (ArgumentException ex4)
			{
				throw new InvalidMetadataPropertyException(string.Format(CultureInfo.InvariantCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Exception_WebServiceSystemPropertyParser_cs6"), new object[1] { text }), (Exception)ex4);
			}
			if (!type.IsSubclassOf(typeof(HttpWebClientProtocol)))
			{
				throw new InvalidMetadataPropertyException(string.Format(CultureInfo.InvariantCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Exception_WebServiceSystemPropertyParser_cs8"), new object[1] { text }));
			}
		}
		return type;
	}
}
