using System;
using System.Globalization;
using System.IO;
using System.Reflection;
using System.Security.Principal;
using System.ServiceModel;
using System.ServiceModel.Channels;
using System.Text.RegularExpressions;
using Microsoft.BusinessData;
using Microsoft.BusinessData.MetadataModel;
using Microsoft.BusinessData.MetadataModel.Collections;
using Microsoft.BusinessData.SystemSpecific.Wcf;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.BusinessData.SystemSpecific.Wcf
{
	// Token: 0x020037B8 RID: 14264
	internal static class WcfSystemPropertyParser
	{
		// Token: 0x0602104F RID: 135247 RVA: 0x00B7466C File Offset: 0x00B7286C
		internal static Uri GetWebProxyUri(INamedPropertyDictionary lobSystemInstanceProperties, string webProxyConfigurationPropertyName, out bool useDefaultWebProxy)
		{
			if (lobSystemInstanceProperties == null)
			{
				throw new ArgumentNullException("lobSystemInstanceProperties");
			}
			if (string.IsNullOrEmpty(webProxyConfigurationPropertyName))
			{
				throw new ArgumentNullException("webProxyConfigurationPropertyName");
			}
			useDefaultWebProxy = false;
			if (lobSystemInstanceProperties.ContainsKey(webProxyConfigurationPropertyName))
			{
				object obj = lobSystemInstanceProperties[webProxyConfigurationPropertyName];
				string text = obj as string;
				if (text != null && (text = text.Trim()).Length != 0)
				{
					if (text.Equals("Default", StringComparison.OrdinalIgnoreCase))
					{
						useDefaultWebProxy = true;
						return null;
					}
					try
					{
						return new Uri(text);
					}
					catch (UriFormatException)
					{
						goto IL_0082;
					}
				}
				Uri uri = obj as Uri;
				if (uri != null)
				{
					return uri;
				}
				IL_0082:
				throw new InvalidMetadataPropertyException(string.Format(CultureInfo.InvariantCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Exception_WcfSystemPropertyParser_cs0"), new object[] { "WebProxyServerConfiguration", obj }));
			}
			return null;
		}

		// Token: 0x06021050 RID: 135248 RVA: 0x00B74748 File Offset: 0x00B72948
		internal static WcfAuthenticationMode GetWcfAuthenticationMode(INamedPropertyDictionary lobSystemInstanceProperties, string authenticationModePropertyName)
		{
			if (lobSystemInstanceProperties == null)
			{
				throw new ArgumentNullException("lobSystemInstanceProperties");
			}
			if (string.IsNullOrEmpty(authenticationModePropertyName))
			{
				throw new ArgumentNullException("authenticationModePropertyName");
			}
			WcfAuthenticationMode wcfAuthenticationMode = WcfAuthenticationMode.PassThrough;
			if (lobSystemInstanceProperties.ContainsKey(authenticationModePropertyName))
			{
				string text = lobSystemInstanceProperties[authenticationModePropertyName] as string;
				if (!string.IsNullOrEmpty(text))
				{
					try
					{
						wcfAuthenticationMode = (WcfAuthenticationMode)Enum.Parse(typeof(WcfAuthenticationMode), text);
						goto IL_0124;
					}
					catch (ArgumentException ex)
					{
						ULS.SendTraceTag(1630893110U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Unexpected, "Unable to convert '{0}' to WcfAuthenticationMode. Exception : {1}", new object[]
						{
							text,
							ex.ToString()
						});
						throw new InvalidMetadataPropertyException(string.Format(CultureInfo.InvariantCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Exception_WcfSystemPropertyParser_cs1"), new object[] { authenticationModePropertyName, text }));
					}
				}
				ULS.SendTraceTag(1630893111U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.High, "'{0}' property was not of type '{1}'", new object[]
				{
					authenticationModePropertyName,
					typeof(WcfAuthenticationMode)
				});
				throw new InvalidMetadataPropertyException(string.Format(CultureInfo.InvariantCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Exception_WcfSystemPropertyParser_cs1"), new object[] { authenticationModePropertyName, text }));
			}
			IL_0124:
			ULS.SendTraceTag(1630893112U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, "Chose '{0}' auth mode", new object[] { wcfAuthenticationMode.ToString() });
			return wcfAuthenticationMode;
		}

		// Token: 0x06021051 RID: 135249 RVA: 0x00B748BC File Offset: 0x00B72ABC
		internal static WcfSerializerMode GetWcfSerializerMode(INamedPropertyDictionary lobSystemProperties)
		{
			if (lobSystemProperties == null)
			{
				throw new ArgumentNullException("lobSystemProperties");
			}
			string text = "WcfSerializer";
			WcfSerializerMode wcfSerializerMode = WcfSerializerMode.Default;
			if (lobSystemProperties.ContainsKey(text))
			{
				string text2 = lobSystemProperties[text] as string;
				if (!string.IsNullOrEmpty(text2))
				{
					try
					{
						wcfSerializerMode = (WcfSerializerMode)Enum.Parse(typeof(WcfSerializerMode), text2);
						goto IL_012A;
					}
					catch (ArgumentException ex)
					{
						ULS.SendTraceTag(1664562034U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.High, "Unable to convert '{0}' to WcfSerializerMode. Exception : {1}", new object[]
						{
							text2,
							ex.ToString()
						});
						throw new InvalidMetadataPropertyException(string.Format(CultureInfo.InvariantCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Exception_WcfSystemPropertyParser_cs1"), new object[]
						{
							text,
							lobSystemProperties[text]
						}));
					}
				}
				ULS.SendTraceTag(1664562035U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.High, "'{0}' property was not of type '{1}'", new object[]
				{
					text,
					typeof(WcfSerializerMode)
				});
				throw new InvalidMetadataPropertyException(string.Format(CultureInfo.InvariantCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Exception_WcfSystemPropertyParser_cs1"), new object[]
				{
					text,
					lobSystemProperties[text]
				}));
			}
			IL_012A:
			ULS.SendTraceTag(1664562036U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, "Chose '{0}' serializer mode", new object[] { wcfSerializerMode.ToString() });
			return wcfSerializerMode;
		}

		// Token: 0x06021052 RID: 135250 RVA: 0x00B74A34 File Offset: 0x00B72C34
		internal static TokenImpersonationLevel GetWcfImpersonationLevel(INamedPropertyDictionary lobSystemInstanceProperties)
		{
			string text = "WcfImpersonationLevel";
			if (lobSystemInstanceProperties == null)
			{
				throw new ArgumentNullException("lobSystemInstanceProperties");
			}
			TokenImpersonationLevel tokenImpersonationLevel = TokenImpersonationLevel.Impersonation;
			if (lobSystemInstanceProperties.ContainsKey(text))
			{
				object obj = lobSystemInstanceProperties[text];
				if (obj == null || !(obj is TokenImpersonationLevel))
				{
					string text2;
					if ((text2 = obj as string) != null && !string.IsNullOrEmpty(text2))
					{
						try
						{
							tokenImpersonationLevel = (TokenImpersonationLevel)Enum.Parse(typeof(TokenImpersonationLevel), text2);
							goto IL_013F;
						}
						catch (ArgumentException ex)
						{
							ULS.SendTraceTag(1630893113U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Unexpected, "Unable to convert '{0}' to TokenImpersonationLevel. Exception : {1}", new object[]
							{
								text2,
								ex.ToString()
							});
							throw new InvalidMetadataPropertyException(string.Format(CultureInfo.InvariantCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Exception_WcfSystemPropertyParser_cs1"), new object[] { text, obj }));
						}
					}
					ULS.SendTraceTag(1630893153U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Unexpected, "'{0}' property was not of type '{1}'", new object[]
					{
						text,
						typeof(TokenImpersonationLevel)
					});
					throw new InvalidMetadataPropertyException(string.Format(CultureInfo.InvariantCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Exception_WcfSystemPropertyParser_cs1"), new object[] { text, obj }));
				}
				tokenImpersonationLevel = (TokenImpersonationLevel)obj;
			}
			IL_013F:
			ULS.SendTraceTag(1630893154U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, "Chose '{0}' impersonation level", new object[] { tokenImpersonationLevel.ToString() });
			return tokenImpersonationLevel;
		}

		// Token: 0x06021053 RID: 135251 RVA: 0x00B74BC0 File Offset: 0x00B72DC0
		internal static MetadataDiscoveryMode GetMetadataDiscoveryMode(INamedPropertyDictionary lobSystemProperties, string metadataDiscoveryModePropertyName)
		{
			if (lobSystemProperties == null)
			{
				throw new ArgumentNullException("lobSystemProperties");
			}
			if (string.IsNullOrEmpty(metadataDiscoveryModePropertyName))
			{
				throw new ArgumentNullException("metadataDiscoveryModePropertyName");
			}
			MetadataDiscoveryMode metadataDiscoveryMode = MetadataDiscoveryMode.WsMetadataExchange;
			if (lobSystemProperties.ContainsKey(metadataDiscoveryModePropertyName))
			{
				string text = lobSystemProperties[metadataDiscoveryModePropertyName] as string;
				if (!string.IsNullOrEmpty(text))
				{
					try
					{
						metadataDiscoveryMode = (MetadataDiscoveryMode)Enum.Parse(typeof(MetadataDiscoveryMode), text);
						goto IL_0133;
					}
					catch (ArgumentException ex)
					{
						ULS.SendTraceTag(1630893155U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.High, "Unable to convert '{0}' to MetadataDiscoveryMode. Exception : {1}", new object[]
						{
							text,
							ex.ToString()
						});
						throw new InvalidMetadataPropertyException(string.Format(CultureInfo.InvariantCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Exception_WcfSystemPropertyParser_cs1"), new object[]
						{
							metadataDiscoveryModePropertyName,
							lobSystemProperties[metadataDiscoveryModePropertyName]
						}));
					}
				}
				ULS.SendTraceTag(1630893156U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.High, "'{0}' property was not of type '{1}'", new object[]
				{
					metadataDiscoveryModePropertyName,
					typeof(MetadataDiscoveryMode)
				});
				throw new InvalidMetadataPropertyException(string.Format(CultureInfo.InvariantCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Exception_WcfSystemPropertyParser_cs1"), new object[]
				{
					metadataDiscoveryModePropertyName,
					lobSystemProperties[metadataDiscoveryModePropertyName]
				}));
			}
			IL_0133:
			ULS.SendTraceTag(1630893157U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, "Chose '{0}' auth mode", new object[] { metadataDiscoveryMode.ToString() });
			return metadataDiscoveryMode;
		}

		// Token: 0x06021054 RID: 135252 RVA: 0x00B74D40 File Offset: 0x00B72F40
		internal static string GetWcfProxyNamespace(INamedPropertyDictionary lobSystemProperties)
		{
			if (lobSystemProperties == null)
			{
				throw new ArgumentNullException("lobSystemProperties");
			}
			if (lobSystemProperties.ContainsKey("WcfProxyNamespace"))
			{
				object obj = lobSystemProperties["WcfProxyNamespace"];
				string text = obj as string;
				if (text != null)
				{
					text = text.Trim();
					if (text.Length != 0)
					{
						return text;
					}
				}
				ULS.SendTraceTag(1630893158U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Unexpected, "'{0}' property does not contain valid Type of System.String.", new object[] { "WcfProxyNamespace" });
				throw new InvalidMetadataPropertyException(string.Format(CultureInfo.InvariantCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Exception_WcfSystemPropertyParser_cs2"), new object[] { "WcfProxyNamespace" }));
			}
			ULS.SendTraceTag(1630893159U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Unexpected, "'{0}' property was not defined in LobSystem properties.", new object[] { "WcfProxyNamespace" });
			throw new MissingMetadataPropertyException(string.Format(CultureInfo.InvariantCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Exception_WcfSystemPropertyParser_cs3"), new object[] { "WcfProxyNamespace" }));
		}

		// Token: 0x06021055 RID: 135253 RVA: 0x00B74E3E File Offset: 0x00B7303E
		internal static Type GetWcfPortProxyType(INamedPropertyDictionary properties, Assembly proxyAssembly)
		{
			return WcfSystemPropertyParser.GetWcfClientBaseTypeInternal("WcfPortProxyType", properties, proxyAssembly);
		}

		// Token: 0x06021056 RID: 135254 RVA: 0x00B74E4C File Offset: 0x00B7304C
		internal static Type GetWcfClientBaseType(INamedPropertyDictionary properties)
		{
			return WcfSystemPropertyParser.GetWcfClientBaseTypeInternal("WcfPortProxyType", properties, null);
		}

		// Token: 0x06021057 RID: 135255 RVA: 0x00B74E5C File Offset: 0x00B7305C
		internal static Uri GetUri(INamedPropertyDictionary metadataObjectProperties, string uriPropertyName)
		{
			if (metadataObjectProperties == null)
			{
				throw new ArgumentNullException("metadataObjectProperties");
			}
			if (string.IsNullOrEmpty(uriPropertyName))
			{
				throw new ArgumentNullException("uriPropertyName");
			}
			Uri uri = null;
			if (metadataObjectProperties.ContainsKey(uriPropertyName))
			{
				object obj = metadataObjectProperties[uriPropertyName];
				string text = obj as string;
				if (text != null)
				{
					try
					{
						uri = new Uri(text.Trim());
						string text2 = uri.Scheme.ToLowerInvariant();
						if (text2 != Uri.UriSchemeHttp && text2 != Uri.UriSchemeHttps && !SPFarm.Local.ContainsGenericAllowedListValue(SPFarm.AdditionalValidBCSEndpointUriSchemes, text2))
						{
							ULS.SendTraceTag(504226142U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.High, "Invalid URI Scheme found for Property: {0} having value as: {1}, Can allowlist additional schemes in AdditionalValidBCSEndpointUriSchemes via SPFarm.Local.AddGenericAllowedListValue.", new object[] { uriPropertyName, obj });
							throw new InvalidMetadataPropertyException(string.Format(CultureInfo.InvariantCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Exception_WcfSystemPropertyParser_cs4"), new object[] { uriPropertyName, obj }));
						}
						return uri;
					}
					catch (UriFormatException ex)
					{
						throw new InvalidMetadataPropertyException(string.Format(CultureInfo.InvariantCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Exception_WcfSystemPropertyParser_cs4"), new object[] { uriPropertyName, obj }), ex);
					}
				}
				throw new InvalidMetadataPropertyException(string.Format(CultureInfo.InvariantCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Exception_WcfSystemPropertyParser_cs1"), new object[] { uriPropertyName, obj }));
			}
			throw new MissingMetadataPropertyException(string.Format(CultureInfo.InvariantCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Exception_WcfSystemPropertyParser_cs5"), new object[] { uriPropertyName }));
		}

		// Token: 0x06021058 RID: 135256 RVA: 0x00B74FFC File Offset: 0x00B731FC
		internal static Uri[] GetUris(INamedPropertyDictionary metadataObjectProperties, string uriPropertyName)
		{
			if (metadataObjectProperties == null)
			{
				throw new ArgumentNullException("metadataObjectProperties");
			}
			if (string.IsNullOrEmpty(uriPropertyName))
			{
				throw new ArgumentNullException("uriPropertyName");
			}
			Uri[] array = null;
			if (!metadataObjectProperties.ContainsKey(uriPropertyName))
			{
				throw new MissingMetadataPropertyException(string.Format(CultureInfo.InvariantCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Exception_WcfSystemPropertyParser_cs5"), new object[] { uriPropertyName }));
			}
			object obj = metadataObjectProperties[uriPropertyName];
			string text = obj as string;
			if (text != null)
			{
				text = text.Trim();
				string[] array2 = Regex.Split(text, "\\s+");
				array = new Uri[array2.Length];
				for (int i = 0; i < array2.Length; i++)
				{
					try
					{
						string text2 = array2[i];
						array[i] = new Uri(text2.Trim());
						string text3 = array[i].Scheme.ToLowerInvariant();
						if (text3 != Uri.UriSchemeHttp && text3 != Uri.UriSchemeHttps && !SPFarm.Local.ContainsGenericAllowedListValue(SPFarm.AdditionalValidBCSEndpointUriSchemes, text3))
						{
							ULS.SendTraceTag(504226141U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.High, "Invalid URI Scheme found for Property: {0} having value as: {1}, Can allowlist additional schemes in AdditionalValidBCSEndpointUriSchemes via SPFarm.Local.AddGenericAllowedListValue.", new object[] { uriPropertyName, obj });
							throw new InvalidMetadataPropertyException(string.Format(CultureInfo.InvariantCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Exception_WcfSystemPropertyParser_cs4"), new object[] { uriPropertyName, obj }));
						}
					}
					catch (UriFormatException ex)
					{
						throw new InvalidMetadataPropertyException(string.Format(CultureInfo.InvariantCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Exception_WcfSystemPropertyParser_cs4"), new object[] { uriPropertyName, obj }), ex);
					}
				}
				return array;
			}
			throw new InvalidMetadataPropertyException(string.Format(CultureInfo.InvariantCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Exception_WcfSystemPropertyParser_cs1"), new object[] { uriPropertyName, obj }));
		}

		// Token: 0x06021059 RID: 135257 RVA: 0x00B751E0 File Offset: 0x00B733E0
		internal static string GetWcfBindingProviderTypeName(INamedPropertyDictionary lobSystemInstanceProperties, bool throwIfNotFound)
		{
			if (lobSystemInstanceProperties == null)
			{
				throw new ArgumentNullException("lobSystemInstanceProperties");
			}
			string text = null;
			if (lobSystemInstanceProperties.ContainsKey("WcfBindingProviderImplementation"))
			{
				text = lobSystemInstanceProperties["WcfBindingProviderImplementation"] as string;
				if (text != null)
				{
					text = text.Trim();
				}
			}
			if (text == null && throwIfNotFound)
			{
				throw new InvalidMetadataPropertyException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_WcfSystemPropertyParser_InvalidBindingProviderPropertyType"), new object[] { "WcfBindingProviderImplementation" }));
			}
			return text;
		}

		// Token: 0x0602105A RID: 135258 RVA: 0x00B7525C File Offset: 0x00B7345C
		internal static IWcfBindingProvider GetWcfBindingProvider(string wcfBindingProviderTypeName)
		{
			if (string.IsNullOrEmpty(wcfBindingProviderTypeName))
			{
				throw new ArgumentNullException("wcfBindingProviderTypeName");
			}
			Type type = null;
			try
			{
				type = Type.GetType(wcfBindingProviderTypeName.Trim(), true);
			}
			catch (TypeLoadException ex)
			{
				throw new InvalidMetadataPropertyException(string.Format(CultureInfo.InvariantCulture, Resources.ResourceManager.GetString("ApplicationRegistry_WcfSystemPropertyParser_BadBindingProvider"), new object[] { "WcfBindingProviderImplementation", wcfBindingProviderTypeName }), ex);
			}
			catch (FileNotFoundException ex2)
			{
				throw new InvalidMetadataPropertyException(string.Format(CultureInfo.InvariantCulture, Resources.ResourceManager.GetString("ApplicationRegistry_WcfSystemPropertyParser_BadBindingProvider"), new object[] { "WcfBindingProviderImplementation", wcfBindingProviderTypeName }), ex2);
			}
			catch (FileLoadException ex3)
			{
				throw new InvalidMetadataPropertyException(string.Format(CultureInfo.InvariantCulture, Resources.ResourceManager.GetString("ApplicationRegistry_WcfSystemPropertyParser_BadBindingProvider"), new object[] { "WcfBindingProviderImplementation", wcfBindingProviderTypeName }), ex3);
			}
			catch (ArgumentException ex4)
			{
				throw new InvalidMetadataPropertyException(string.Format(CultureInfo.InvariantCulture, Resources.ResourceManager.GetString("ApplicationRegistry_WcfSystemPropertyParser_BadBindingProvider"), new object[] { "WcfBindingProviderImplementation", wcfBindingProviderTypeName }), ex4);
			}
			IWcfBindingProvider wcfBindingProvider = null;
			try
			{
				wcfBindingProvider = (IWcfBindingProvider)Activator.CreateInstance(type);
			}
			catch (InvalidCastException ex5)
			{
				throw new InvalidMetadataPropertyException(string.Format(CultureInfo.InvariantCulture, Resources.ResourceManager.GetString("ApplicationRegistry_WcfSystemPropertyParser_IncorrectBindingProviderExtendedType"), new object[]
				{
					"WcfBindingProviderImplementation",
					wcfBindingProviderTypeName,
					typeof(IWcfBindingProvider)
				}), ex5);
			}
			catch (MissingMethodException ex6)
			{
				throw new InvalidMetadataPropertyException(string.Format(CultureInfo.InvariantCulture, Resources.ResourceManager.GetString("ApplicationRegistry_WcfSystemPropertyParser_IncorrectBindingProviderExtendedType"), new object[]
				{
					"WcfBindingProviderImplementation",
					wcfBindingProviderTypeName,
					typeof(IWcfBindingProvider)
				}), ex6);
			}
			catch (TargetInvocationException ex7)
			{
				if (ULS.ShouldTrace(ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.High))
				{
					ULS.SendTraceTag(1630893161U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.High, "Error while instantiating WCF Binding Provider Type: " + type.AssemblyQualifiedName);
					Exception ex8 = ex7;
					int num = 1;
					while (ex8 != null)
					{
						ULS.SendTraceTag(1630893162U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.High, "Inner exception " + num + ": ");
						ULS.SendTraceTag(1630893163U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.High, ex8.ToString());
						ex8 = ex8.InnerException;
						num++;
					}
				}
				throw ex7.InnerException;
			}
			return wcfBindingProvider;
		}

		// Token: 0x0602105B RID: 135259 RVA: 0x00B7550C File Offset: 0x00B7370C
		internal static Type GetSoapHeaderType(INamedPropertyDictionary lobSystemInstanceProperties, string soapHeaderTypePropertyName)
		{
			if (lobSystemInstanceProperties == null)
			{
				throw new ArgumentNullException("lobSystemInstanceProperties");
			}
			if (string.IsNullOrEmpty(soapHeaderTypePropertyName))
			{
				throw new ArgumentNullException("soapHeaderTypePropertyName");
			}
			if (!lobSystemInstanceProperties.ContainsKey(soapHeaderTypePropertyName))
			{
				return null;
			}
			object obj = lobSystemInstanceProperties[soapHeaderTypePropertyName];
			string text = obj as string;
			if (text == null)
			{
				throw new InvalidMetadataPropertyException(string.Format(CultureInfo.InvariantCulture, Resources.ResourceManager.GetString("ApplicationRegistry_WcfSystemPropertyParser_InvalidSoapHeaderPropertyValue"), new object[] { soapHeaderTypePropertyName }));
			}
			Type type;
			try
			{
				type = Type.GetType(text, true);
			}
			catch (TypeLoadException ex)
			{
				throw new InvalidMetadataPropertyException(string.Format(CultureInfo.InvariantCulture, Resources.ResourceManager.GetString("ApplicationRegistry_WcfSystemPropertyParser_BadCustomSoapHeader"), new object[] { soapHeaderTypePropertyName, text }), ex);
			}
			catch (FileNotFoundException ex2)
			{
				throw new InvalidMetadataPropertyException(string.Format(CultureInfo.InvariantCulture, Resources.ResourceManager.GetString("ApplicationRegistry_WcfSystemPropertyParser_BadCustomSoapHeader"), new object[] { soapHeaderTypePropertyName, text }), ex2);
			}
			catch (FileLoadException ex3)
			{
				throw new InvalidMetadataPropertyException(string.Format(CultureInfo.InvariantCulture, Resources.ResourceManager.GetString("ApplicationRegistry_WcfSystemPropertyParser_BadCustomSoapHeader"), new object[] { soapHeaderTypePropertyName, text }), ex3);
			}
			catch (ArgumentException ex4)
			{
				throw new InvalidMetadataPropertyException(string.Format(CultureInfo.InvariantCulture, Resources.ResourceManager.GetString("ApplicationRegistry_WcfSystemPropertyParser_BadCustomSoapHeader"), new object[] { soapHeaderTypePropertyName, text }), ex4);
			}
			if (!type.IsSubclassOf(typeof(MessageHeader)))
			{
				throw new InvalidMetadataPropertyException(string.Format(CultureInfo.InvariantCulture, Resources.ResourceManager.GetString("ApplicationRegistry_WcfSystemPropertyParser_IncorrectMessageHeaderExtendedType"), new object[]
				{
					soapHeaderTypePropertyName,
					type,
					typeof(MessageHeader)
				}));
			}
			return type;
		}

		// Token: 0x0602105C RID: 135260 RVA: 0x00B756FC File Offset: 0x00B738FC
		internal static Type GetType(INamedPropertyDictionary properties, string propertyName)
		{
			if (properties == null)
			{
				throw new ArgumentNullException("properties");
			}
			if (string.IsNullOrEmpty(propertyName))
			{
				throw new ArgumentNullException("propertyName");
			}
			object obj = properties[propertyName];
			string text = obj as string;
			if (text != null)
			{
				try
				{
					return Type.GetType(text, true);
				}
				catch (TypeLoadException ex)
				{
					ULS.SendTraceTag(1630893164U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Unexpected, ex.ToString());
					ULS.SendExceptionTag(1630893165U, ULSCat.msoulscat_SPS_BusinessData, ex);
					throw new InvalidMetadataPropertyException(string.Format(CultureInfo.InvariantCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Exception_WcfSystemPropertyParser_cs4"), new object[] { propertyName, obj }));
				}
				catch (FileNotFoundException ex2)
				{
					ULS.SendTraceTag(1630893166U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Unexpected, ex2.ToString());
					ULS.SendExceptionTag(1630893167U, ULSCat.msoulscat_SPS_BusinessData, ex2);
					throw new InvalidMetadataPropertyException(string.Format(CultureInfo.InvariantCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Exception_WcfSystemPropertyParser_cs4"), new object[] { propertyName, obj }));
				}
				catch (FileLoadException ex3)
				{
					ULS.SendTraceTag(1630893168U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Unexpected, ex3.ToString());
					ULS.SendExceptionTag(1630893169U, ULSCat.msoulscat_SPS_BusinessData, ex3);
					throw new InvalidMetadataPropertyException(string.Format(CultureInfo.InvariantCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Exception_WcfSystemPropertyParser_cs4"), new object[] { propertyName, obj }));
				}
				catch (BadImageFormatException ex4)
				{
					ULS.SendTraceTag(1630893170U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Unexpected, ex4.ToString());
					ULS.SendExceptionTag(1630893171U, ULSCat.msoulscat_SPS_BusinessData, ex4);
					throw new InvalidMetadataPropertyException(string.Format(CultureInfo.InvariantCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Exception_WcfSystemPropertyParser_cs4"), new object[] { propertyName, obj }));
				}
				catch (ArgumentException ex5)
				{
					ULS.SendTraceTag(1630893172U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Unexpected, ex5.ToString());
					ULS.SendExceptionTag(1630893173U, ULSCat.msoulscat_SPS_BusinessData, ex5);
					throw new InvalidMetadataPropertyException(string.Format(CultureInfo.InvariantCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Exception_WcfSystemPropertyParser_cs4"), new object[] { propertyName, obj }));
				}
			}
			ULS.SendTraceTag(1630893174U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Unexpected, "Property " + propertyName + " was not a string");
			throw new InvalidMetadataPropertyException(string.Format(CultureInfo.InvariantCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Exception_WcfSystemPropertyParser_cs4"), new object[] { propertyName, obj }));
		}

		// Token: 0x0602105D RID: 135261 RVA: 0x00B759B8 File Offset: 0x00B73BB8
		internal static FieldInfo GetField(INamedPropertyDictionary properties, string propertyName, Type type)
		{
			if (properties == null)
			{
				throw new ArgumentNullException("properties");
			}
			if (string.IsNullOrEmpty(propertyName))
			{
				throw new ArgumentNullException("propertyName");
			}
			if (type == null)
			{
				throw new ArgumentNullException("type");
			}
			object obj = properties[propertyName];
			string text = obj as string;
			if (text == null)
			{
				ULS.SendTraceTag(1630893176U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Unexpected, "Property " + propertyName + " was not a string");
				ULS.SendTraceTag(1630893177U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, "");
				throw new InvalidMetadataPropertyException(string.Format(CultureInfo.InvariantCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Exception_WcfSystemPropertyParser_cs4"), new object[] { propertyName, obj }));
			}
			FieldInfo field = type.GetField(text);
			if (field != null)
			{
				return field;
			}
			ULS.SendTraceTag(1630893175U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Unexpected, string.Concat(new object[] { "Did not find field '", text, "' in type '", type, "'" }));
			throw new InvalidMetadataPropertyException(string.Format(CultureInfo.InvariantCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Exception_WcfSystemPropertyParser_cs4"), new object[] { propertyName, obj }));
		}

		// Token: 0x0602105E RID: 135262 RVA: 0x00B75AFC File Offset: 0x00B73CFC
		internal static string GetString(INamedPropertyDictionary properties, string propertyName)
		{
			if (properties == null)
			{
				throw new ArgumentNullException("properties");
			}
			if (string.IsNullOrEmpty(propertyName))
			{
				throw new ArgumentNullException("propertyName");
			}
			object obj = properties[propertyName];
			string text = obj as string;
			if (text != null)
			{
				return text;
			}
			throw new InvalidMetadataPropertyException(string.Format(CultureInfo.InvariantCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Exception_WcfSystemPropertyParser_cs4"), new object[] { propertyName, obj }));
		}

		// Token: 0x0602105F RID: 135263 RVA: 0x00B75B6C File Offset: 0x00B73D6C
		internal static bool GetBoolean(INamedPropertyDictionary properties, string propertyName, bool defaultValue)
		{
			if (properties == null)
			{
				throw new ArgumentNullException("properties");
			}
			if (string.IsNullOrEmpty(propertyName))
			{
				throw new ArgumentNullException("propertyName");
			}
			bool flag = defaultValue;
			if (properties.ContainsKey(propertyName))
			{
				object obj = properties[propertyName];
				try
				{
					flag = (bool)obj;
				}
				catch (InvalidCastException)
				{
					throw new InvalidMetadataPropertyException(string.Format(CultureInfo.InvariantCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Exception_WcfSystemPropertyParser_cs1"), new object[] { propertyName, obj }));
				}
			}
			return flag;
		}

		// Token: 0x06021060 RID: 135264 RVA: 0x00B75BF8 File Offset: 0x00B73DF8
		internal static bool IsIgnoreCertificateErrors(INamedPropertyDictionary lobSystemProperties)
		{
			if (lobSystemProperties == null)
			{
				throw new ArgumentNullException("lobSystemProperties");
			}
			string text = "IgnoreCertificateErrors";
			bool flag = false;
			if (lobSystemProperties.ContainsKey(text))
			{
				object obj = lobSystemProperties[text];
				try
				{
					flag = (bool)obj;
				}
				catch (InvalidCastException)
				{
					throw new InvalidMetadataPropertyException(string.Format(CultureInfo.InvariantCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Exception_WcfSystemPropertyParser_cs1"), new object[] { text, obj }));
				}
			}
			return flag;
		}

		// Token: 0x06021061 RID: 135265 RVA: 0x00B75C78 File Offset: 0x00B73E78
		private static Type GetWcfClientBaseTypeInternal(string clientBaseTypePropertyName, INamedPropertyDictionary lobSystemProperties, Assembly assembly)
		{
			if (lobSystemProperties == null)
			{
				throw new ArgumentNullException("lobSystemProperties");
			}
			if (string.IsNullOrEmpty(clientBaseTypePropertyName))
			{
				throw new ArgumentNullException("clientBaseTypePropertyName");
			}
			Type type = null;
			if (lobSystemProperties.ContainsKey(clientBaseTypePropertyName))
			{
				object obj = lobSystemProperties[clientBaseTypePropertyName];
				string text = obj as string;
				if (text == null)
				{
					throw new InvalidMetadataPropertyException(string.Format(CultureInfo.InvariantCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Exception_WcfSystemPropertyParser_cs7"), new object[] { "WebServiceProxyType", obj }));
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
					throw new InvalidMetadataPropertyException(string.Format(CultureInfo.InvariantCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Exception_WcfSystemPropertyParser_cs6"), new object[] { obj }), ex);
				}
				catch (FileNotFoundException ex2)
				{
					throw new InvalidMetadataPropertyException(string.Format(CultureInfo.InvariantCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Exception_WcfSystemPropertyParser_cs6"), new object[] { obj }), ex2);
				}
				catch (FileLoadException ex3)
				{
					throw new InvalidMetadataPropertyException(string.Format(CultureInfo.InvariantCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Exception_WcfSystemPropertyParser_cs6"), new object[] { obj }), ex3);
				}
				catch (ArgumentException ex4)
				{
					throw new InvalidMetadataPropertyException(string.Format(CultureInfo.InvariantCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Exception_WcfSystemPropertyParser_cs6"), new object[] { obj }), ex4);
				}
				Type baseType = type.BaseType;
				if (!baseType.IsGenericType || (baseType.GetGenericTypeDefinition() != typeof(ClientBase<>) && baseType.GetGenericTypeDefinition() != typeof(BdcClientBase<>)))
				{
					ULS.SendTraceTag(1630893160U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Unexpected, "Clientbase type was not of type '" + typeof(ClientBase<>) + "'");
					throw new InvalidMetadataPropertyException(string.Format(CultureInfo.InvariantCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Exception_WcfSystemPropertyParser_cs8"), new object[] { type }));
				}
			}
			return type;
		}
	}
}
