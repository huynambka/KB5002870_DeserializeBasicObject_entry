using System;
using System.Globalization;
using System.Net;
using Microsoft.BusinessData;
using Microsoft.BusinessData.Infrastructure.Collections;
using Microsoft.BusinessData.MetadataModel;
using Microsoft.BusinessData.MetadataModel.Collections;
using Microsoft.BusinessData.SystemSpecific.OData;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.BusinessData.SystemSpecific.OData;

internal static class ODataSystemPropertyParser
{
	internal static ODataAuthenticationMode GetAuthenticationMode(INamedPropertyDictionary metadataObjectProperties, string authenticationModePropertyName)
	{
		//IL_00af: Unknown result type (might be due to invalid IL or missing references)
		if (metadataObjectProperties == null)
		{
			throw new ArgumentNullException("metadataObjectProperties");
		}
		if (string.IsNullOrEmpty(authenticationModePropertyName))
		{
			throw new ArgumentNullException("authenticationModePropertyName");
		}
		ODataAuthenticationMode result = ODataAuthenticationMode.PassThrough;
		if (((IReadOnlyDictionary<string, object>)(object)metadataObjectProperties).ContainsKey(authenticationModePropertyName))
		{
			string text = ((IReadOnlyDictionary<string, object>)(object)metadataObjectProperties)[authenticationModePropertyName] as string;
			if (string.IsNullOrEmpty(text))
			{
				throw new InvalidMetadataPropertyException(string.Format(CultureInfo.InvariantCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Exception_ODataSystemPropertyParser_cs1"), new object[2]
				{
					authenticationModePropertyName,
					((IReadOnlyDictionary<string, object>)(object)metadataObjectProperties)[authenticationModePropertyName]
				}));
			}
			if (!Enum.TryParse<ODataAuthenticationMode>(text.Trim(), ignoreCase: true, out result))
			{
				ULS.SendTraceTag(1853209u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.High, "Unknown OData Authentication Mode value : {0}. Reverting to PassThrough authentication.", text);
				result = ODataAuthenticationMode.PassThrough;
			}
		}
		return result;
	}

	internal static WebProxy GetWebProxy(INamedPropertyDictionary metadataObjectProperties, string webProxyConfigurationPropertyName)
	{
		//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
		if (metadataObjectProperties == null)
		{
			throw new ArgumentNullException("metadataObjectProperties");
		}
		if (string.IsNullOrEmpty(webProxyConfigurationPropertyName))
		{
			throw new ArgumentNullException("webProxyConfigurationPropertyName");
		}
		if (((IReadOnlyDictionary<string, object>)(object)metadataObjectProperties).ContainsKey(webProxyConfigurationPropertyName))
		{
			object obj = ((IReadOnlyDictionary<string, object>)(object)metadataObjectProperties)[webProxyConfigurationPropertyName];
			string text2;
			if (obj is string text && (text2 = text.Trim()).Length != 0)
			{
				if (text2.Equals("Default", StringComparison.OrdinalIgnoreCase))
				{
					return null;
				}
				return new WebProxy(new Uri(text2));
			}
			Uri uri = obj as Uri;
			if (uri != null)
			{
				return new WebProxy(uri);
			}
			throw new InvalidMetadataPropertyException(string.Format(CultureInfo.InvariantCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Exception_ODataSystemPropertyParser_cs0"), new object[2] { "ODataProxyServerConfiguration", obj }));
		}
		return null;
	}

	internal static string GetUri(INamedPropertyDictionary properties, string uriPropertyName)
	{
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		if (properties == null)
		{
			throw new ArgumentNullException("properties");
		}
		if (((IReadOnlyDictionary<string, object>)(object)properties).ContainsKey(uriPropertyName))
		{
			string text = ((IReadOnlyDictionary<string, object>)(object)properties)[uriPropertyName] as string;
			if (!string.IsNullOrEmpty(text))
			{
				return text.Trim();
			}
			throw new InvalidMetadataPropertyException(string.Format(CultureInfo.InvariantCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Exception_ODataSystemPropertyParser_cs2"), new object[1] { uriPropertyName }));
		}
		throw new MissingMetadataPropertyException(string.Format(CultureInfo.InvariantCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Exception_ODataSystemPropertyParser_cs5"), new object[1] { uriPropertyName }));
	}

	internal static string GetODataServiceVersion(INamedPropertyDictionary lobSystemProperties)
	{
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		string text = "2.0";
		if (lobSystemProperties == null)
		{
			throw new ArgumentNullException("lobSystemProperties");
		}
		if (((IReadOnlyDictionary<string, object>)(object)lobSystemProperties).ContainsKey("ODataServicesVersion"))
		{
			text = ((IReadOnlyDictionary<string, object>)(object)lobSystemProperties)["ODataServicesVersion"] as string;
			if (string.Compare(text, "1.0", StringComparison.OrdinalIgnoreCase) != 0 && string.Compare(text, "2.0", StringComparison.OrdinalIgnoreCase) != 0)
			{
				throw new InvalidMetadataPropertyException(string.Format(CultureInfo.InvariantCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Exception_ODataSystemPropertyParser_cs4"), new object[2] { "ODataServicesVersion", text }));
			}
		}
		return text;
	}

	internal static string GetODataFormat(INamedPropertyDictionary lobSystemProperties)
	{
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		string text = null;
		if (lobSystemProperties == null)
		{
			throw new ArgumentNullException("lobSystemProperties");
		}
		if (((IReadOnlyDictionary<string, object>)(object)lobSystemProperties).ContainsKey("ODataFormat"))
		{
			text = ((IReadOnlyDictionary<string, object>)(object)lobSystemProperties)["ODataFormat"] as string;
			if (string.Compare(text, "application/atom+xml", StringComparison.OrdinalIgnoreCase) != 0 && string.Compare(text, "application/json", StringComparison.OrdinalIgnoreCase) != 0 && string.Compare(text, "application/xml", StringComparison.OrdinalIgnoreCase) != 0)
			{
				throw new InvalidMetadataPropertyException(string.Format(CultureInfo.InvariantCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Exception_ODataSystemPropertyParser_cs4"), new object[2] { "ODataFormat", text }));
			}
		}
		return text;
	}

	internal static bool GetBoolean(INamedPropertyDictionary properties, string propertyName, bool defaultValue)
	{
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		if (properties == null)
		{
			throw new ArgumentNullException("properties");
		}
		if (string.IsNullOrWhiteSpace(propertyName))
		{
			throw new ArgumentNullException("propertyName");
		}
		bool result = defaultValue;
		if (((IReadOnlyDictionary<string, object>)(object)properties).ContainsKey(propertyName))
		{
			object obj = ((IReadOnlyDictionary<string, object>)(object)properties)[propertyName];
			try
			{
				result = (bool)obj;
			}
			catch (InvalidCastException)
			{
				throw new InvalidMetadataPropertyException(string.Format(CultureInfo.InvariantCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Exception_ODataSystemPropertyParser_cs1"), new object[2] { propertyName, obj }));
			}
		}
		return result;
	}

	internal static ODataExtensionProvider GetODataExtensionProvider(string providerName)
	{
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Expected O, but got Unknown
		ODataExtensionProvider result = null;
		if (!string.IsNullOrEmpty(providerName))
		{
			Type type = null;
			try
			{
				type = Type.GetType(providerName.Trim());
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(1888774u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.High, "Exeception in instantiating the ODataExtensionProvider. Provide Name : {0}", providerName);
				ULS.SendTraceTag(1888775u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.High, ex.ToString());
			}
			if (type != null)
			{
				try
				{
					result = (ODataExtensionProvider)Activator.CreateInstance(type);
				}
				catch (Exception ex2)
				{
					ULS.SendTraceTag(1888776u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.High, "Exeception in instantiating the ODataExtensionProvider. Provide Name : {0}", providerName);
					ULS.SendTraceTag(1888777u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.High, ex2.ToString());
				}
			}
		}
		return result;
	}

	internal static string GetODataExtensionProviderProperty(INamedPropertyDictionary lobProperties)
	{
		string result = null;
		string text = null;
		text = "ODataExtensionProvider";
		if (((IReadOnlyDictionary<string, object>)(object)lobProperties).ContainsKey(text))
		{
			result = ((IReadOnlyDictionary<string, object>)(object)lobProperties)[text] as string;
		}
		return result;
	}

	internal static string GetConnectionSettingsId(INamedPropertyDictionary namedProperties)
	{
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		string text = string.Empty;
		if (((IReadOnlyDictionary<string, object>)(object)namedProperties).ContainsKey("ODataConnectionSettingsId"))
		{
			text = (string)((IReadOnlyDictionary<string, object>)(object)namedProperties)["ODataConnectionSettingsId"];
			if (string.IsNullOrWhiteSpace(text))
			{
				throw new InvalidMetadataPropertyException(string.Format(CultureInfo.InvariantCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Exception_ODataSystemPropertyParser_cs1"), new object[2]
				{
					"ODataConnectionSettingsId",
					string.Empty
				}));
			}
		}
		return text;
	}
}
