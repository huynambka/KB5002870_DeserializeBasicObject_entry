using System;
using System.Globalization;
using System.IO;
using System.Net;
using System.Reflection;
using System.Web.Services.Protocols;
using Microsoft.BusinessData;
using Microsoft.BusinessData.MetadataModel;
using Microsoft.BusinessData.MetadataModel.Collections;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.BusinessData.SystemSpecific.WebService
{
	// Token: 0x020037C4 RID: 14276
	internal static class WebServiceSystemPropertyParser
	{
		// Token: 0x060210C3 RID: 135363 RVA: 0x00B7963C File Offset: 0x00B7783C
		internal static WebProxy GetWebProxy(INamedPropertyDictionary lobSystemInstanceProperties)
		{
			if (lobSystemInstanceProperties == null)
			{
				throw new ArgumentNullException("lobSystemInstanceProperties");
			}
			WebProxy webProxy = null;
			if (lobSystemInstanceProperties.ContainsKey("WebProxyServerConfiguration"))
			{
				string text = lobSystemInstanceProperties["WebProxyServerConfiguration"] as string;
				WebProxy webProxy2 = ((text == null) ? (lobSystemInstanceProperties["WebProxyServerConfiguration"] as WebProxy) : null);
				if (!string.IsNullOrEmpty(text))
				{
					webProxy = new WebProxy(text.Trim());
				}
				else
				{
					if (webProxy2 == null)
					{
						throw new InvalidMetadataPropertyException(string.Format(CultureInfo.InvariantCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Exception_WebServiceSystemPropertyParser_cs0"), new object[] { "WebProxyServerConfiguration", text }));
					}
					webProxy = webProxy2;
				}
			}
			return webProxy;
		}

		// Token: 0x060210C4 RID: 135364 RVA: 0x00B796E0 File Offset: 0x00B778E0
		internal static HttpAuthenticationMode GetHttpAuthenticationMode(INamedPropertyDictionary metadataObjectProperties, string authenticationModePropertyName)
		{
			if (metadataObjectProperties == null)
			{
				throw new ArgumentNullException("metadataObjectProperties");
			}
			HttpAuthenticationMode httpAuthenticationMode = HttpAuthenticationMode.PassThrough;
			if (metadataObjectProperties.ContainsKey(authenticationModePropertyName))
			{
				string text = metadataObjectProperties[authenticationModePropertyName] as string;
				if (string.IsNullOrEmpty(text))
				{
					throw new InvalidMetadataPropertyException(string.Format(CultureInfo.InvariantCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Exception_WebServiceSystemPropertyParser_cs1"), new object[]
					{
						authenticationModePropertyName,
						metadataObjectProperties[authenticationModePropertyName]
					}));
				}
				httpAuthenticationMode = (HttpAuthenticationMode)Enum.Parse(typeof(HttpAuthenticationMode), text.Trim());
			}
			ULS.SendTraceTag(1651127090U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Monitorable, "Chose {0} auth mode", new object[] { httpAuthenticationMode });
			return httpAuthenticationMode;
		}

		// Token: 0x060210C5 RID: 135365 RVA: 0x00B79798 File Offset: 0x00B77998
		internal static string GetWebServiceProxyNamespace(INamedPropertyDictionary lobSystemProperties)
		{
			if (lobSystemProperties == null)
			{
				throw new ArgumentNullException("lobSystemProperties");
			}
			if (!lobSystemProperties.ContainsKey("WebServiceProxyNamespace"))
			{
				throw new MissingMetadataPropertyException(string.Format(CultureInfo.InvariantCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Exception_WebServiceSystemPropertyParser_cs3"), new object[] { "WebServiceProxyNamespace" }));
			}
			string text = lobSystemProperties["WebServiceProxyNamespace"] as string;
			if (!string.IsNullOrEmpty(text))
			{
				return text.Trim();
			}
			throw new InvalidMetadataPropertyException(string.Format(CultureInfo.InvariantCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Exception_WebServiceSystemPropertyParser_cs2"), new object[] { "WebServiceProxyNamespace" }));
		}

		// Token: 0x060210C6 RID: 135366 RVA: 0x00B79840 File Offset: 0x00B77A40
		internal static string GetWebServiceProxyProtocol(INamedPropertyDictionary lobSystemProperties)
		{
			if (lobSystemProperties == null)
			{
				throw new ArgumentNullException("lobSystemProperties");
			}
			string text = "SOAP";
			if (lobSystemProperties.ContainsKey("WebServiceProxyProtocol"))
			{
				text = lobSystemProperties["WebServiceProxyProtocol"] as string;
				if (string.IsNullOrEmpty(text))
				{
					throw new InvalidMetadataPropertyException(string.Format(CultureInfo.InvariantCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Exception_WebServiceSystemPropertyParser_cs2"), new object[] { "WebServiceProxyProtocol" }));
				}
				text = text.Trim();
			}
			return text;
		}

		// Token: 0x060210C7 RID: 135367 RVA: 0x00B798C0 File Offset: 0x00B77AC0
		internal static Uri GetUri(INamedPropertyDictionary metadataObjectProperties, string uriPropertyName)
		{
			if (metadataObjectProperties == null)
			{
				throw new ArgumentNullException("metadataObjectProperties");
			}
			Uri uri = null;
			if (metadataObjectProperties.ContainsKey(uriPropertyName))
			{
				string text = metadataObjectProperties[uriPropertyName] as string;
				if (!string.IsNullOrEmpty(text))
				{
					try
					{
						uri = new Uri(text.Trim());
						string text2 = uri.Scheme.ToLowerInvariant();
						if (text2 != Uri.UriSchemeHttp && text2 != Uri.UriSchemeHttps && !SPFarm.Local.ContainsGenericAllowedListValue(SPFarm.AdditionalValidBCSEndpointUriSchemes, text2))
						{
							ULS.SendTraceTag(504226143U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.High, "Invalid URI Scheme found for Property: {0} having value as: {1}, Can allowlist additional schemes in AdditionalValidBCSEndpointUriSchemes via SPFarm.Local.AddGenericAllowedListValue.", new object[] { uriPropertyName, text });
							throw new InvalidMetadataPropertyException(string.Format(CultureInfo.InvariantCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Exception_WebServiceSystemPropertyParser_cs4"), new object[] { uriPropertyName, text }));
						}
						return uri;
					}
					catch (UriFormatException ex)
					{
						throw new InvalidMetadataPropertyException(string.Format(CultureInfo.InvariantCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Exception_WebServiceSystemPropertyParser_cs4"), new object[] { uriPropertyName, text }), ex);
					}
				}
				throw new InvalidMetadataPropertyException(string.Format(CultureInfo.InvariantCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Exception_WebServiceSystemPropertyParser_cs1"), new object[] { uriPropertyName, text }));
			}
			throw new MissingMetadataPropertyException(string.Format(CultureInfo.InvariantCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Exception_WebServiceSystemPropertyParser_cs5"), new object[] { uriPropertyName }));
		}

		// Token: 0x060210C8 RID: 135368 RVA: 0x00B79A50 File Offset: 0x00B77C50
		internal static Type GetWebServicePortProxyType(INamedPropertyDictionary properties, Assembly proxyAssembly)
		{
			return WebServiceSystemPropertyParser.GetWebServiceProxyTypeInternal("WebServicePortProxyType", properties, proxyAssembly);
		}

		// Token: 0x060210C9 RID: 135369 RVA: 0x00B79A5E File Offset: 0x00B77C5E
		internal static Type GetWebServiceProxyType(INamedPropertyDictionary properties)
		{
			return WebServiceSystemPropertyParser.GetWebServiceProxyTypeInternal("WebServiceProxyType", properties, null);
		}

		// Token: 0x060210CA RID: 135370 RVA: 0x00B79A6C File Offset: 0x00B77C6C
		private static Type GetWebServiceProxyTypeInternal(string proxyTypePropertyName, INamedPropertyDictionary lobSystemProperties, Assembly assembly)
		{
			if (lobSystemProperties == null)
			{
				throw new ArgumentNullException("lobSystemProperties");
			}
			string text = null;
			Type type = null;
			if (lobSystemProperties.ContainsKey(proxyTypePropertyName))
			{
				text = lobSystemProperties[proxyTypePropertyName] as string;
				if (text == null)
				{
					throw new InvalidMetadataPropertyException(string.Format(CultureInfo.InvariantCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Exception_WebServiceSystemPropertyParser_cs7"), new object[]
					{
						"WebServiceProxyType",
						lobSystemProperties[proxyTypePropertyName]
					}));
				}
				text = text.Trim();
				try
				{
					if (assembly == null)
					{
						type = Type.GetType(text, true);
					}
					else
					{
						type = assembly.GetType(text, true);
					}
				}
				catch (TypeLoadException ex)
				{
					throw new InvalidMetadataPropertyException(string.Format(CultureInfo.InvariantCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Exception_WebServiceSystemPropertyParser_cs6"), new object[] { text }), ex);
				}
				catch (FileNotFoundException ex2)
				{
					throw new InvalidMetadataPropertyException(string.Format(CultureInfo.InvariantCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Exception_WebServiceSystemPropertyParser_cs6"), new object[] { text }), ex2);
				}
				catch (FileLoadException ex3)
				{
					throw new InvalidMetadataPropertyException(string.Format(CultureInfo.InvariantCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Exception_WebServiceSystemPropertyParser_cs6"), new object[] { text }), ex3);
				}
				catch (ArgumentException ex4)
				{
					throw new InvalidMetadataPropertyException(string.Format(CultureInfo.InvariantCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Exception_WebServiceSystemPropertyParser_cs6"), new object[] { text }), ex4);
				}
				if (!type.IsSubclassOf(typeof(HttpWebClientProtocol)))
				{
					throw new InvalidMetadataPropertyException(string.Format(CultureInfo.InvariantCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Exception_WebServiceSystemPropertyParser_cs8"), new object[] { text }));
				}
			}
			return type;
		}
	}
}
