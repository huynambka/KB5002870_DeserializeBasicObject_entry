using System;
using System.Globalization;
using System.Net;
using Microsoft.BusinessData;
using Microsoft.BusinessData.MetadataModel;
using Microsoft.BusinessData.MetadataModel.Collections;
using Microsoft.BusinessData.SystemSpecific.OData;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.BusinessData.SystemSpecific.OData
{
	// Token: 0x0200379E RID: 14238
	internal static class ODataSystemPropertyParser
	{
		// Token: 0x06020F9D RID: 135069 RVA: 0x00B6CD1C File Offset: 0x00B6AF1C
		internal static ODataAuthenticationMode GetAuthenticationMode(INamedPropertyDictionary metadataObjectProperties, string authenticationModePropertyName)
		{
			if (metadataObjectProperties == null)
			{
				throw new ArgumentNullException("metadataObjectProperties");
			}
			if (string.IsNullOrEmpty(authenticationModePropertyName))
			{
				throw new ArgumentNullException("authenticationModePropertyName");
			}
			ODataAuthenticationMode odataAuthenticationMode = ODataAuthenticationMode.PassThrough;
			if (metadataObjectProperties.ContainsKey(authenticationModePropertyName))
			{
				string text = metadataObjectProperties[authenticationModePropertyName] as string;
				if (string.IsNullOrEmpty(text))
				{
					throw new InvalidMetadataPropertyException(string.Format(CultureInfo.InvariantCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Exception_ODataSystemPropertyParser_cs1"), new object[]
					{
						authenticationModePropertyName,
						metadataObjectProperties[authenticationModePropertyName]
					}));
				}
				if (!Enum.TryParse<ODataAuthenticationMode>(text.Trim(), true, out odataAuthenticationMode))
				{
					ULS.SendTraceTag(1853209U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.High, "Unknown OData Authentication Mode value : {0}. Reverting to PassThrough authentication.", new object[] { text });
					odataAuthenticationMode = ODataAuthenticationMode.PassThrough;
				}
			}
			return odataAuthenticationMode;
		}

		// Token: 0x06020F9E RID: 135070 RVA: 0x00B6CDE0 File Offset: 0x00B6AFE0
		internal static WebProxy GetWebProxy(INamedPropertyDictionary metadataObjectProperties, string webProxyConfigurationPropertyName)
		{
			if (metadataObjectProperties == null)
			{
				throw new ArgumentNullException("metadataObjectProperties");
			}
			if (string.IsNullOrEmpty(webProxyConfigurationPropertyName))
			{
				throw new ArgumentNullException("webProxyConfigurationPropertyName");
			}
			if (!metadataObjectProperties.ContainsKey(webProxyConfigurationPropertyName))
			{
				return null;
			}
			object obj = metadataObjectProperties[webProxyConfigurationPropertyName];
			string text = obj as string;
			if (text != null && (text = text.Trim()).Length != 0)
			{
				if (text.Equals("Default", StringComparison.OrdinalIgnoreCase))
				{
					return null;
				}
				return new WebProxy(new Uri(text));
			}
			else
			{
				Uri uri = obj as Uri;
				if (uri != null)
				{
					return new WebProxy(uri);
				}
				throw new InvalidMetadataPropertyException(string.Format(CultureInfo.InvariantCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Exception_ODataSystemPropertyParser_cs0"), new object[] { "ODataProxyServerConfiguration", obj }));
			}
		}

		// Token: 0x06020F9F RID: 135071 RVA: 0x00B6CEA4 File Offset: 0x00B6B0A4
		internal static string GetUri(INamedPropertyDictionary properties, string uriPropertyName)
		{
			if (properties == null)
			{
				throw new ArgumentNullException("properties");
			}
			if (!properties.ContainsKey(uriPropertyName))
			{
				throw new MissingMetadataPropertyException(string.Format(CultureInfo.InvariantCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Exception_ODataSystemPropertyParser_cs5"), new object[] { uriPropertyName }));
			}
			string text = properties[uriPropertyName] as string;
			if (!string.IsNullOrEmpty(text))
			{
				return text.Trim();
			}
			throw new InvalidMetadataPropertyException(string.Format(CultureInfo.InvariantCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Exception_ODataSystemPropertyParser_cs2"), new object[] { uriPropertyName }));
		}

		// Token: 0x06020FA0 RID: 135072 RVA: 0x00B6CF3C File Offset: 0x00B6B13C
		internal static string GetODataServiceVersion(INamedPropertyDictionary lobSystemProperties)
		{
			string text = "2.0";
			if (lobSystemProperties == null)
			{
				throw new ArgumentNullException("lobSystemProperties");
			}
			if (lobSystemProperties.ContainsKey("ODataServicesVersion"))
			{
				text = lobSystemProperties["ODataServicesVersion"] as string;
				if (string.Compare(text, "1.0", StringComparison.OrdinalIgnoreCase) != 0 && string.Compare(text, "2.0", StringComparison.OrdinalIgnoreCase) != 0)
				{
					throw new InvalidMetadataPropertyException(string.Format(CultureInfo.InvariantCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Exception_ODataSystemPropertyParser_cs4"), new object[] { "ODataServicesVersion", text }));
				}
			}
			return text;
		}

		// Token: 0x06020FA1 RID: 135073 RVA: 0x00B6CFCC File Offset: 0x00B6B1CC
		internal static string GetODataFormat(INamedPropertyDictionary lobSystemProperties)
		{
			string text = null;
			if (lobSystemProperties == null)
			{
				throw new ArgumentNullException("lobSystemProperties");
			}
			if (lobSystemProperties.ContainsKey("ODataFormat"))
			{
				text = lobSystemProperties["ODataFormat"] as string;
				if (string.Compare(text, "application/atom+xml", StringComparison.OrdinalIgnoreCase) != 0 && string.Compare(text, "application/json", StringComparison.OrdinalIgnoreCase) != 0 && string.Compare(text, "application/xml", StringComparison.OrdinalIgnoreCase) != 0)
				{
					throw new InvalidMetadataPropertyException(string.Format(CultureInfo.InvariantCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Exception_ODataSystemPropertyParser_cs4"), new object[] { "ODataFormat", text }));
				}
			}
			return text;
		}

		// Token: 0x06020FA2 RID: 135074 RVA: 0x00B6D068 File Offset: 0x00B6B268
		internal static bool GetBoolean(INamedPropertyDictionary properties, string propertyName, bool defaultValue)
		{
			if (properties == null)
			{
				throw new ArgumentNullException("properties");
			}
			if (string.IsNullOrWhiteSpace(propertyName))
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
					throw new InvalidMetadataPropertyException(string.Format(CultureInfo.InvariantCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Exception_ODataSystemPropertyParser_cs1"), new object[] { propertyName, obj }));
				}
			}
			return flag;
		}

		// Token: 0x06020FA3 RID: 135075 RVA: 0x00B6D0F4 File Offset: 0x00B6B2F4
		internal static ODataExtensionProvider GetODataExtensionProvider(string providerName)
		{
			ODataExtensionProvider odataExtensionProvider = null;
			if (!string.IsNullOrEmpty(providerName))
			{
				Type type = null;
				try
				{
					type = Type.GetType(providerName.Trim());
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(1888774U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.High, "Exeception in instantiating the ODataExtensionProvider. Provide Name : {0}", new object[] { providerName });
					ULS.SendTraceTag(1888775U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.High, ex.ToString());
				}
				if (type != null)
				{
					try
					{
						odataExtensionProvider = (ODataExtensionProvider)Activator.CreateInstance(type);
					}
					catch (Exception ex2)
					{
						ULS.SendTraceTag(1888776U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.High, "Exeception in instantiating the ODataExtensionProvider. Provide Name : {0}", new object[] { providerName });
						ULS.SendTraceTag(1888777U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.High, ex2.ToString());
					}
				}
			}
			return odataExtensionProvider;
		}

		// Token: 0x06020FA4 RID: 135076 RVA: 0x00B6D1D0 File Offset: 0x00B6B3D0
		internal static string GetODataExtensionProviderProperty(INamedPropertyDictionary lobProperties)
		{
			string text = null;
			string text2 = "ODataExtensionProvider";
			if (lobProperties.ContainsKey(text2))
			{
				text = lobProperties[text2] as string;
			}
			return text;
		}

		// Token: 0x06020FA5 RID: 135077 RVA: 0x00B6D200 File Offset: 0x00B6B400
		internal static string GetConnectionSettingsId(INamedPropertyDictionary namedProperties)
		{
			string text = string.Empty;
			if (namedProperties.ContainsKey("ODataConnectionSettingsId"))
			{
				text = (string)namedProperties["ODataConnectionSettingsId"];
				if (string.IsNullOrWhiteSpace(text))
				{
					throw new InvalidMetadataPropertyException(string.Format(CultureInfo.InvariantCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Exception_ODataSystemPropertyParser_cs1"), new object[]
					{
						"ODataConnectionSettingsId",
						string.Empty
					}));
				}
			}
			return text;
		}
	}
}
