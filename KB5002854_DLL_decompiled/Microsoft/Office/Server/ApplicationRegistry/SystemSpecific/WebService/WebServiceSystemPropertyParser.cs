using System;
using System.Globalization;
using System.IO;
using System.Net;
using System.Web.Services.Protocols;
using Microsoft.Office.Server.ApplicationRegistry.MetadataModel;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Portal.WebControls;

namespace Microsoft.Office.Server.ApplicationRegistry.SystemSpecific.WebService;

[Obsolete("O12 Application Registry API is deprecated. Please use BusinessData.", false)]
internal static class WebServiceSystemPropertyParser
{
	public const string WebProxyConfigurationPropertyName = "WebProxyServerConfiguration";

	public const string WebServiceProxyNamespacePropertyName = "WebServiceProxyNamespace";

	public const string WebServiceProxyProtocolPropertyName = "WebServiceProxyProtocol";

	public const string WebServiceProxyTypePropertyName = "WebServiceProxyType";

	internal static WebProxy GetWebProxy(NamedPropertyDictionary lobSystemInstanceProperties)
	{
		if (lobSystemInstanceProperties == null)
		{
			throw new ArgumentNullException("lobSystemInstanceProperties");
		}
		WebProxy result = null;
		if (lobSystemInstanceProperties.ContainsKey("WebProxyServerConfiguration"))
		{
			object obj = lobSystemInstanceProperties["WebProxyServerConfiguration"];
			if (obj is string && obj != null && !obj.Equals(""))
			{
				result = new WebProxy((string)obj);
			}
			else
			{
				if (!(obj is WebProxy))
				{
					throw new InvalidMetadataPropertyException(string.Format(CultureInfo.InvariantCulture, StringResourceManager.GetString((LocStringId)8826), new object[2] { "WebProxyServerConfiguration", obj }));
				}
				result = (WebProxy)obj;
			}
		}
		return result;
	}

	internal static HttpAuthenticationMode GetHttpAuthenticationMode(NamedPropertyDictionary metadataObjectProperties, string authenticationModePropertyName)
	{
		if (metadataObjectProperties == null)
		{
			throw new ArgumentNullException("metadataObjectProperties");
		}
		HttpAuthenticationMode httpAuthenticationMode = HttpAuthenticationMode.RevertToSelf;
		if (metadataObjectProperties.ContainsKey(authenticationModePropertyName))
		{
			object obj = metadataObjectProperties[authenticationModePropertyName];
			if (obj == null || !(obj is HttpAuthenticationMode))
			{
				throw new InvalidMetadataPropertyException(string.Format(CultureInfo.InvariantCulture, StringResourceManager.GetString((LocStringId)8827), new object[2] { authenticationModePropertyName, obj }));
			}
			httpAuthenticationMode = (HttpAuthenticationMode)obj;
		}
		if (PortalLog.ShouldLog(PortalLogLevel.Information, ULSCat.msoulscat_SPS_BusinessData))
		{
			PortalLog.LogStringTag(926508086u, ULSCat.msoulscat_SPS_BusinessData, "Chose " + httpAuthenticationMode.ToString() + " auth mode");
		}
		return httpAuthenticationMode;
	}

	internal static string GetWebServiceProxyNamespace(NamedPropertyDictionary lobSystemProperties)
	{
		if (lobSystemProperties == null)
		{
			throw new ArgumentNullException("lobSystemProperties");
		}
		if (lobSystemProperties.ContainsKey("WebServiceProxyNamespace"))
		{
			object obj = lobSystemProperties["WebServiceProxyNamespace"];
			if (obj is string && !obj.Equals(""))
			{
				return (string)obj;
			}
			throw new InvalidMetadataPropertyException(string.Format(CultureInfo.InvariantCulture, StringResourceManager.GetString((LocStringId)8828), new object[1] { "WebServiceProxyNamespace" }));
		}
		throw new MissingMetadataPropertyException(string.Format(CultureInfo.InvariantCulture, StringResourceManager.GetString((LocStringId)8829), new object[1] { "WebServiceProxyNamespace" }));
	}

	internal static string GetWebServiceProxyProtocol(NamedPropertyDictionary lobSystemProperties)
	{
		if (lobSystemProperties == null)
		{
			throw new ArgumentNullException("lobSystemProperties");
		}
		string result = "SOAP";
		if (lobSystemProperties.ContainsKey("WebServiceProxyProtocol"))
		{
			object obj = lobSystemProperties["WebServiceProxyProtocol"];
			if (!(obj is string) || obj.Equals(""))
			{
				throw new InvalidMetadataPropertyException(string.Format(CultureInfo.InvariantCulture, StringResourceManager.GetString((LocStringId)8828), new object[1] { "WebServiceProxyProtocol" }));
			}
			result = (string)obj;
		}
		return result;
	}

	internal static Uri GetUri(NamedPropertyDictionary metadataObjectProperties, string uriPropertyName)
	{
		if (metadataObjectProperties == null)
		{
			throw new ArgumentNullException("metadataObjectProperties");
		}
		Uri uri = null;
		if (metadataObjectProperties.ContainsKey(uriPropertyName))
		{
			object obj = metadataObjectProperties[uriPropertyName];
			if (obj != null && obj is string)
			{
				try
				{
					uri = new Uri((string)obj);
					string text = uri.Scheme.ToLowerInvariant();
					if (text != Uri.UriSchemeHttp && text != Uri.UriSchemeHttps && !SPFarm.Local.ContainsGenericAllowedListValue(SPFarm.AdditionalValidBCSEndpointUriSchemes, text))
					{
						PortalLog.LogStringTag(925988405u, ULSCat.msoulscat_SPS_BusinessData, string.Concat("Invalid URI Scheme found for Property: ", uriPropertyName, "having value as: ", obj, ", Can allowlist additional schemes in AdditionalValidBCSEndpointUriSchemes via SPFarm.Local.AddGenericAllowedListValue."));
						throw new InvalidMetadataPropertyException(string.Format(CultureInfo.InvariantCulture, StringResourceManager.GetString((LocStringId)8830), new object[2] { uriPropertyName, obj }));
					}
				}
				catch (UriFormatException inner)
				{
					throw new InvalidMetadataPropertyException(string.Format(CultureInfo.InvariantCulture, StringResourceManager.GetString((LocStringId)8830), new object[2] { uriPropertyName, obj }), inner);
				}
				return uri;
			}
			throw new InvalidMetadataPropertyException(string.Format(CultureInfo.InvariantCulture, StringResourceManager.GetString((LocStringId)8827), new object[2] { uriPropertyName, obj }));
		}
		throw new MissingMetadataPropertyException(string.Format(CultureInfo.InvariantCulture, StringResourceManager.GetString((LocStringId)8831), new object[1] { uriPropertyName }));
	}

	internal static Type GetWebServiceProxyType(NamedPropertyDictionary lobSystemProperties)
	{
		if (lobSystemProperties == null)
		{
			throw new ArgumentNullException("lobSystemProperties");
		}
		string text = null;
		Type type = null;
		if (lobSystemProperties.ContainsKey("WebServiceProxyType"))
		{
			object obj = lobSystemProperties["WebServiceProxyType"];
			if (obj == null || !(obj is string))
			{
				throw new InvalidMetadataPropertyException(string.Format(CultureInfo.InvariantCulture, StringResourceManager.GetString((LocStringId)8833), new object[2] { "WebServiceProxyType", obj }));
			}
			text = (string)obj;
			try
			{
				type = Type.GetType(text, throwOnError: true);
			}
			catch (TypeLoadException inner)
			{
				throw new InvalidMetadataPropertyException(string.Format(CultureInfo.InvariantCulture, StringResourceManager.GetString((LocStringId)8832), new object[1] { obj }), inner);
			}
			catch (FileNotFoundException inner2)
			{
				throw new InvalidMetadataPropertyException(string.Format(CultureInfo.InvariantCulture, StringResourceManager.GetString((LocStringId)8832), new object[1] { obj }), inner2);
			}
			catch (FileLoadException inner3)
			{
				throw new InvalidMetadataPropertyException(string.Format(CultureInfo.InvariantCulture, StringResourceManager.GetString((LocStringId)8832), new object[1] { obj }), inner3);
			}
			catch (ArgumentException inner4)
			{
				throw new InvalidMetadataPropertyException(string.Format(CultureInfo.InvariantCulture, StringResourceManager.GetString((LocStringId)8832), new object[1] { obj }), inner4);
			}
			if (!type.IsSubclassOf(typeof(HttpWebClientProtocol)))
			{
				throw new InvalidMetadataPropertyException(string.Concat("The LobSystem Property has an invalid value (or type) '", obj, "'; the type should be a sub class of HttpWebClientProtocol"));
			}
		}
		return type;
	}
}
