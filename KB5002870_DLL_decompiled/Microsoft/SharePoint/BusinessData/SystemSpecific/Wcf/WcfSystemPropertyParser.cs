using System;
using System.Globalization;
using System.IO;
using System.Reflection;
using System.Security.Principal;
using System.ServiceModel;
using System.ServiceModel.Channels;
using System.Text.RegularExpressions;
using Microsoft.BusinessData;
using Microsoft.BusinessData.Infrastructure.Collections;
using Microsoft.BusinessData.MetadataModel;
using Microsoft.BusinessData.MetadataModel.Collections;
using Microsoft.BusinessData.SystemSpecific.Wcf;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.BusinessData.SystemSpecific.Wcf;

internal static class WcfSystemPropertyParser
{
	internal static Uri GetWebProxyUri(INamedPropertyDictionary lobSystemInstanceProperties, string webProxyConfigurationPropertyName, out bool useDefaultWebProxy)
	{
		//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
		if (lobSystemInstanceProperties == null)
		{
			throw new ArgumentNullException("lobSystemInstanceProperties");
		}
		if (string.IsNullOrEmpty(webProxyConfigurationPropertyName))
		{
			throw new ArgumentNullException("webProxyConfigurationPropertyName");
		}
		useDefaultWebProxy = false;
		if (((IReadOnlyDictionary<string, object>)(object)lobSystemInstanceProperties).ContainsKey(webProxyConfigurationPropertyName))
		{
			object obj = ((IReadOnlyDictionary<string, object>)(object)lobSystemInstanceProperties)[webProxyConfigurationPropertyName];
			string text2;
			if (obj is string text && (text2 = text.Trim()).Length != 0)
			{
				if (text2.Equals("Default", StringComparison.OrdinalIgnoreCase))
				{
					useDefaultWebProxy = true;
					return null;
				}
				try
				{
					return new Uri(text2);
				}
				catch (UriFormatException)
				{
				}
			}
			else
			{
				Uri uri = obj as Uri;
				if (uri != null)
				{
					return uri;
				}
			}
			throw new InvalidMetadataPropertyException(string.Format(CultureInfo.InvariantCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Exception_WcfSystemPropertyParser_cs0"), new object[2] { "WebProxyServerConfiguration", obj }));
		}
		return null;
	}

	internal static WcfAuthenticationMode GetWcfAuthenticationMode(INamedPropertyDictionary lobSystemInstanceProperties, string authenticationModePropertyName)
	{
		//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_011e: Unknown result type (might be due to invalid IL or missing references)
		if (lobSystemInstanceProperties == null)
		{
			throw new ArgumentNullException("lobSystemInstanceProperties");
		}
		if (string.IsNullOrEmpty(authenticationModePropertyName))
		{
			throw new ArgumentNullException("authenticationModePropertyName");
		}
		WcfAuthenticationMode wcfAuthenticationMode = WcfAuthenticationMode.PassThrough;
		if (((IReadOnlyDictionary<string, object>)(object)lobSystemInstanceProperties).ContainsKey(authenticationModePropertyName))
		{
			string text = ((IReadOnlyDictionary<string, object>)(object)lobSystemInstanceProperties)[authenticationModePropertyName] as string;
			if (string.IsNullOrEmpty(text))
			{
				ULS.SendTraceTag(1630893111u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.High, "'{0}' property was not of type '{1}'", authenticationModePropertyName, typeof(WcfAuthenticationMode));
				throw new InvalidMetadataPropertyException(string.Format(CultureInfo.InvariantCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Exception_WcfSystemPropertyParser_cs1"), new object[2] { authenticationModePropertyName, text }));
			}
			try
			{
				wcfAuthenticationMode = (WcfAuthenticationMode)Enum.Parse(typeof(WcfAuthenticationMode), text);
			}
			catch (ArgumentException ex)
			{
				ULS.SendTraceTag(1630893110u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Unexpected, "Unable to convert '{0}' to WcfAuthenticationMode. Exception : {1}", text, ex.ToString());
				throw new InvalidMetadataPropertyException(string.Format(CultureInfo.InvariantCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Exception_WcfSystemPropertyParser_cs1"), new object[2] { authenticationModePropertyName, text }));
			}
		}
		ULS.SendTraceTag(1630893112u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, "Chose '{0}' auth mode", wcfAuthenticationMode.ToString());
		return wcfAuthenticationMode;
	}

	internal static WcfSerializerMode GetWcfSerializerMode(INamedPropertyDictionary lobSystemProperties)
	{
		//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0124: Unknown result type (might be due to invalid IL or missing references)
		if (lobSystemProperties == null)
		{
			throw new ArgumentNullException("lobSystemProperties");
		}
		string text = "WcfSerializer";
		WcfSerializerMode wcfSerializerMode = WcfSerializerMode.Default;
		if (((IReadOnlyDictionary<string, object>)(object)lobSystemProperties).ContainsKey(text))
		{
			string text2 = ((IReadOnlyDictionary<string, object>)(object)lobSystemProperties)[text] as string;
			if (string.IsNullOrEmpty(text2))
			{
				ULS.SendTraceTag(1664562035u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.High, "'{0}' property was not of type '{1}'", text, typeof(WcfSerializerMode));
				throw new InvalidMetadataPropertyException(string.Format(CultureInfo.InvariantCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Exception_WcfSystemPropertyParser_cs1"), new object[2]
				{
					text,
					((IReadOnlyDictionary<string, object>)(object)lobSystemProperties)[text]
				}));
			}
			try
			{
				wcfSerializerMode = (WcfSerializerMode)Enum.Parse(typeof(WcfSerializerMode), text2);
			}
			catch (ArgumentException ex)
			{
				ULS.SendTraceTag(1664562034u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.High, "Unable to convert '{0}' to WcfSerializerMode. Exception : {1}", text2, ex.ToString());
				throw new InvalidMetadataPropertyException(string.Format(CultureInfo.InvariantCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Exception_WcfSystemPropertyParser_cs1"), new object[2]
				{
					text,
					((IReadOnlyDictionary<string, object>)(object)lobSystemProperties)[text]
				}));
			}
		}
		ULS.SendTraceTag(1664562036u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, "Chose '{0}' serializer mode", wcfSerializerMode.ToString());
		return wcfSerializerMode;
	}

	internal static TokenImpersonationLevel GetWcfImpersonationLevel(INamedPropertyDictionary lobSystemInstanceProperties)
	{
		//IL_00d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0139: Unknown result type (might be due to invalid IL or missing references)
		string text = "WcfImpersonationLevel";
		if (lobSystemInstanceProperties == null)
		{
			throw new ArgumentNullException("lobSystemInstanceProperties");
		}
		TokenImpersonationLevel tokenImpersonationLevel = TokenImpersonationLevel.Impersonation;
		if (((IReadOnlyDictionary<string, object>)(object)lobSystemInstanceProperties).ContainsKey(text))
		{
			object obj = ((IReadOnlyDictionary<string, object>)(object)lobSystemInstanceProperties)[text];
			if (obj != null && obj is TokenImpersonationLevel)
			{
				tokenImpersonationLevel = (TokenImpersonationLevel)obj;
			}
			else
			{
				if (!(obj is string text2) || string.IsNullOrEmpty(text2))
				{
					ULS.SendTraceTag(1630893153u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Unexpected, "'{0}' property was not of type '{1}'", text, typeof(TokenImpersonationLevel));
					throw new InvalidMetadataPropertyException(string.Format(CultureInfo.InvariantCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Exception_WcfSystemPropertyParser_cs1"), new object[2] { text, obj }));
				}
				try
				{
					tokenImpersonationLevel = (TokenImpersonationLevel)Enum.Parse(typeof(TokenImpersonationLevel), text2);
				}
				catch (ArgumentException ex)
				{
					ULS.SendTraceTag(1630893113u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Unexpected, "Unable to convert '{0}' to TokenImpersonationLevel. Exception : {1}", text2, ex.ToString());
					throw new InvalidMetadataPropertyException(string.Format(CultureInfo.InvariantCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Exception_WcfSystemPropertyParser_cs1"), new object[2] { text, obj }));
				}
			}
		}
		ULS.SendTraceTag(1630893154u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, "Chose '{0}' impersonation level", tokenImpersonationLevel.ToString());
		return tokenImpersonationLevel;
	}

	internal static MetadataDiscoveryMode GetMetadataDiscoveryMode(INamedPropertyDictionary lobSystemProperties, string metadataDiscoveryModePropertyName)
	{
		//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_012d: Unknown result type (might be due to invalid IL or missing references)
		if (lobSystemProperties == null)
		{
			throw new ArgumentNullException("lobSystemProperties");
		}
		if (string.IsNullOrEmpty(metadataDiscoveryModePropertyName))
		{
			throw new ArgumentNullException("metadataDiscoveryModePropertyName");
		}
		MetadataDiscoveryMode metadataDiscoveryMode = MetadataDiscoveryMode.WsMetadataExchange;
		if (((IReadOnlyDictionary<string, object>)(object)lobSystemProperties).ContainsKey(metadataDiscoveryModePropertyName))
		{
			string text = ((IReadOnlyDictionary<string, object>)(object)lobSystemProperties)[metadataDiscoveryModePropertyName] as string;
			if (string.IsNullOrEmpty(text))
			{
				ULS.SendTraceTag(1630893156u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.High, "'{0}' property was not of type '{1}'", metadataDiscoveryModePropertyName, typeof(MetadataDiscoveryMode));
				throw new InvalidMetadataPropertyException(string.Format(CultureInfo.InvariantCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Exception_WcfSystemPropertyParser_cs1"), new object[2]
				{
					metadataDiscoveryModePropertyName,
					((IReadOnlyDictionary<string, object>)(object)lobSystemProperties)[metadataDiscoveryModePropertyName]
				}));
			}
			try
			{
				metadataDiscoveryMode = (MetadataDiscoveryMode)Enum.Parse(typeof(MetadataDiscoveryMode), text);
			}
			catch (ArgumentException ex)
			{
				ULS.SendTraceTag(1630893155u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.High, "Unable to convert '{0}' to MetadataDiscoveryMode. Exception : {1}", text, ex.ToString());
				throw new InvalidMetadataPropertyException(string.Format(CultureInfo.InvariantCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Exception_WcfSystemPropertyParser_cs1"), new object[2]
				{
					metadataDiscoveryModePropertyName,
					((IReadOnlyDictionary<string, object>)(object)lobSystemProperties)[metadataDiscoveryModePropertyName]
				}));
			}
		}
		ULS.SendTraceTag(1630893157u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, "Chose '{0}' auth mode", metadataDiscoveryMode.ToString());
		return metadataDiscoveryMode;
	}

	internal static string GetWcfProxyNamespace(INamedPropertyDictionary lobSystemProperties)
	{
		//IL_00ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		if (lobSystemProperties == null)
		{
			throw new ArgumentNullException("lobSystemProperties");
		}
		if (((IReadOnlyDictionary<string, object>)(object)lobSystemProperties).ContainsKey("WcfProxyNamespace"))
		{
			object obj = ((IReadOnlyDictionary<string, object>)(object)lobSystemProperties)["WcfProxyNamespace"];
			if (obj is string text)
			{
				string text2 = text.Trim();
				if (text2.Length != 0)
				{
					return text2;
				}
			}
			ULS.SendTraceTag(1630893158u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Unexpected, "'{0}' property does not contain valid Type of System.String.", "WcfProxyNamespace");
			throw new InvalidMetadataPropertyException(string.Format(CultureInfo.InvariantCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Exception_WcfSystemPropertyParser_cs2"), new object[1] { "WcfProxyNamespace" }));
		}
		ULS.SendTraceTag(1630893159u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Unexpected, "'{0}' property was not defined in LobSystem properties.", "WcfProxyNamespace");
		throw new MissingMetadataPropertyException(string.Format(CultureInfo.InvariantCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Exception_WcfSystemPropertyParser_cs3"), new object[1] { "WcfProxyNamespace" }));
	}

	internal static Type GetWcfPortProxyType(INamedPropertyDictionary properties, Assembly proxyAssembly)
	{
		return GetWcfClientBaseTypeInternal("WcfPortProxyType", properties, proxyAssembly);
	}

	internal static Type GetWcfClientBaseType(INamedPropertyDictionary properties)
	{
		return GetWcfClientBaseTypeInternal("WcfPortProxyType", properties, null);
	}

	internal static Uri GetUri(INamedPropertyDictionary metadataObjectProperties, string uriPropertyName)
	{
		//IL_011b: Unknown result type (might be due to invalid IL or missing references)
		//IL_017c: Unknown result type (might be due to invalid IL or missing references)
		//IL_014e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00df: Unknown result type (might be due to invalid IL or missing references)
		if (metadataObjectProperties == null)
		{
			throw new ArgumentNullException("metadataObjectProperties");
		}
		if (string.IsNullOrEmpty(uriPropertyName))
		{
			throw new ArgumentNullException("uriPropertyName");
		}
		Uri uri = null;
		if (((IReadOnlyDictionary<string, object>)(object)metadataObjectProperties).ContainsKey(uriPropertyName))
		{
			object obj = ((IReadOnlyDictionary<string, object>)(object)metadataObjectProperties)[uriPropertyName];
			if (obj is string text)
			{
				try
				{
					uri = new Uri(text.Trim());
					string text2 = uri.Scheme.ToLowerInvariant();
					if (text2 != Uri.UriSchemeHttp && text2 != Uri.UriSchemeHttps && !SPFarm.Local.ContainsGenericAllowedListValue(SPFarm.AdditionalValidBCSEndpointUriSchemes, text2))
					{
						ULS.SendTraceTag(504226142u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.High, "Invalid URI Scheme found for Property: {0} having value as: {1}, Can allowlist additional schemes in AdditionalValidBCSEndpointUriSchemes via SPFarm.Local.AddGenericAllowedListValue.", uriPropertyName, obj);
						throw new InvalidMetadataPropertyException(string.Format(CultureInfo.InvariantCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Exception_WcfSystemPropertyParser_cs4"), new object[2] { uriPropertyName, obj }));
					}
				}
				catch (UriFormatException ex)
				{
					throw new InvalidMetadataPropertyException(string.Format(CultureInfo.InvariantCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Exception_WcfSystemPropertyParser_cs4"), new object[2] { uriPropertyName, obj }), (Exception)ex);
				}
				return uri;
			}
			throw new InvalidMetadataPropertyException(string.Format(CultureInfo.InvariantCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Exception_WcfSystemPropertyParser_cs1"), new object[2] { uriPropertyName, obj }));
		}
		throw new MissingMetadataPropertyException(string.Format(CultureInfo.InvariantCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Exception_WcfSystemPropertyParser_cs5"), new object[1] { uriPropertyName }));
	}

	internal static Uri[] GetUris(INamedPropertyDictionary metadataObjectProperties, string uriPropertyName)
	{
		//IL_014d: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0192: Unknown result type (might be due to invalid IL or missing references)
		//IL_0114: Unknown result type (might be due to invalid IL or missing references)
		if (metadataObjectProperties == null)
		{
			throw new ArgumentNullException("metadataObjectProperties");
		}
		if (string.IsNullOrEmpty(uriPropertyName))
		{
			throw new ArgumentNullException("uriPropertyName");
		}
		Uri[] array = null;
		if (((IReadOnlyDictionary<string, object>)(object)metadataObjectProperties).ContainsKey(uriPropertyName))
		{
			object obj = ((IReadOnlyDictionary<string, object>)(object)metadataObjectProperties)[uriPropertyName];
			if (obj is string text)
			{
				string input = text.Trim();
				string[] array2 = Regex.Split(input, "\\s+");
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
							ULS.SendTraceTag(504226141u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.High, "Invalid URI Scheme found for Property: {0} having value as: {1}, Can allowlist additional schemes in AdditionalValidBCSEndpointUriSchemes via SPFarm.Local.AddGenericAllowedListValue.", uriPropertyName, obj);
							throw new InvalidMetadataPropertyException(string.Format(CultureInfo.InvariantCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Exception_WcfSystemPropertyParser_cs4"), new object[2] { uriPropertyName, obj }));
						}
					}
					catch (UriFormatException ex)
					{
						throw new InvalidMetadataPropertyException(string.Format(CultureInfo.InvariantCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Exception_WcfSystemPropertyParser_cs4"), new object[2] { uriPropertyName, obj }), (Exception)ex);
					}
				}
				return array;
			}
			throw new InvalidMetadataPropertyException(string.Format(CultureInfo.InvariantCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Exception_WcfSystemPropertyParser_cs1"), new object[2] { uriPropertyName, obj }));
		}
		throw new MissingMetadataPropertyException(string.Format(CultureInfo.InvariantCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Exception_WcfSystemPropertyParser_cs5"), new object[1] { uriPropertyName }));
	}

	internal static string GetWcfBindingProviderTypeName(INamedPropertyDictionary lobSystemInstanceProperties, bool throwIfNotFound)
	{
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		if (lobSystemInstanceProperties == null)
		{
			throw new ArgumentNullException("lobSystemInstanceProperties");
		}
		string text = null;
		if (((IReadOnlyDictionary<string, object>)(object)lobSystemInstanceProperties).ContainsKey("WcfBindingProviderImplementation"))
		{
			text = ((IReadOnlyDictionary<string, object>)(object)lobSystemInstanceProperties)["WcfBindingProviderImplementation"] as string;
			if (text != null)
			{
				text = text.Trim();
			}
		}
		if (text == null && throwIfNotFound)
		{
			throw new InvalidMetadataPropertyException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_WcfSystemPropertyParser_InvalidBindingProviderPropertyType"), new object[1] { "WcfBindingProviderImplementation" }));
		}
		return text;
	}

	internal static IWcfBindingProvider GetWcfBindingProvider(string wcfBindingProviderTypeName)
	{
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0093: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0107: Unknown result type (might be due to invalid IL or missing references)
		//IL_0165: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_0116: Unknown result type (might be due to invalid IL or missing references)
		//IL_011d: Expected O, but got Unknown
		if (string.IsNullOrEmpty(wcfBindingProviderTypeName))
		{
			throw new ArgumentNullException("wcfBindingProviderTypeName");
		}
		Type type = null;
		try
		{
			type = Type.GetType(wcfBindingProviderTypeName.Trim(), throwOnError: true);
		}
		catch (TypeLoadException ex)
		{
			throw new InvalidMetadataPropertyException(string.Format(CultureInfo.InvariantCulture, Resources.ResourceManager.GetString("ApplicationRegistry_WcfSystemPropertyParser_BadBindingProvider"), new object[2] { "WcfBindingProviderImplementation", wcfBindingProviderTypeName }), (Exception)ex);
		}
		catch (FileNotFoundException ex2)
		{
			throw new InvalidMetadataPropertyException(string.Format(CultureInfo.InvariantCulture, Resources.ResourceManager.GetString("ApplicationRegistry_WcfSystemPropertyParser_BadBindingProvider"), new object[2] { "WcfBindingProviderImplementation", wcfBindingProviderTypeName }), (Exception)ex2);
		}
		catch (FileLoadException ex3)
		{
			throw new InvalidMetadataPropertyException(string.Format(CultureInfo.InvariantCulture, Resources.ResourceManager.GetString("ApplicationRegistry_WcfSystemPropertyParser_BadBindingProvider"), new object[2] { "WcfBindingProviderImplementation", wcfBindingProviderTypeName }), (Exception)ex3);
		}
		catch (ArgumentException ex4)
		{
			throw new InvalidMetadataPropertyException(string.Format(CultureInfo.InvariantCulture, Resources.ResourceManager.GetString("ApplicationRegistry_WcfSystemPropertyParser_BadBindingProvider"), new object[2] { "WcfBindingProviderImplementation", wcfBindingProviderTypeName }), (Exception)ex4);
		}
		IWcfBindingProvider val = null;
		try
		{
			return (IWcfBindingProvider)Activator.CreateInstance(type);
		}
		catch (InvalidCastException ex5)
		{
			throw new InvalidMetadataPropertyException(string.Format(CultureInfo.InvariantCulture, Resources.ResourceManager.GetString("ApplicationRegistry_WcfSystemPropertyParser_IncorrectBindingProviderExtendedType"), new object[3]
			{
				"WcfBindingProviderImplementation",
				wcfBindingProviderTypeName,
				typeof(IWcfBindingProvider)
			}), (Exception)ex5);
		}
		catch (MissingMethodException ex6)
		{
			throw new InvalidMetadataPropertyException(string.Format(CultureInfo.InvariantCulture, Resources.ResourceManager.GetString("ApplicationRegistry_WcfSystemPropertyParser_IncorrectBindingProviderExtendedType"), new object[3]
			{
				"WcfBindingProviderImplementation",
				wcfBindingProviderTypeName,
				typeof(IWcfBindingProvider)
			}), (Exception)ex6);
		}
		catch (TargetInvocationException ex7)
		{
			if (ULS.ShouldTrace(ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.High))
			{
				ULS.SendTraceTag(1630893161u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.High, "Error while instantiating WCF Binding Provider Type: " + type.AssemblyQualifiedName);
				Exception ex8 = ex7;
				int num = 1;
				while (ex8 != null)
				{
					ULS.SendTraceTag(1630893162u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.High, "Inner exception " + num + ": ");
					ULS.SendTraceTag(1630893163u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.High, ex8.ToString());
					ex8 = ex8.InnerException;
					num++;
				}
			}
			throw ex7.InnerException;
		}
	}

	internal static Type GetSoapHeaderType(INamedPropertyDictionary lobSystemInstanceProperties, string soapHeaderTypePropertyName)
	{
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_0123: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0176: Unknown result type (might be due to invalid IL or missing references)
		if (lobSystemInstanceProperties == null)
		{
			throw new ArgumentNullException("lobSystemInstanceProperties");
		}
		if (string.IsNullOrEmpty(soapHeaderTypePropertyName))
		{
			throw new ArgumentNullException("soapHeaderTypePropertyName");
		}
		if (((IReadOnlyDictionary<string, object>)(object)lobSystemInstanceProperties).ContainsKey(soapHeaderTypePropertyName))
		{
			object obj = ((IReadOnlyDictionary<string, object>)(object)lobSystemInstanceProperties)[soapHeaderTypePropertyName];
			if (obj is string text)
			{
				Type type;
				try
				{
					type = Type.GetType(text, throwOnError: true);
				}
				catch (TypeLoadException ex)
				{
					throw new InvalidMetadataPropertyException(string.Format(CultureInfo.InvariantCulture, Resources.ResourceManager.GetString("ApplicationRegistry_WcfSystemPropertyParser_BadCustomSoapHeader"), new object[2] { soapHeaderTypePropertyName, text }), (Exception)ex);
				}
				catch (FileNotFoundException ex2)
				{
					throw new InvalidMetadataPropertyException(string.Format(CultureInfo.InvariantCulture, Resources.ResourceManager.GetString("ApplicationRegistry_WcfSystemPropertyParser_BadCustomSoapHeader"), new object[2] { soapHeaderTypePropertyName, text }), (Exception)ex2);
				}
				catch (FileLoadException ex3)
				{
					throw new InvalidMetadataPropertyException(string.Format(CultureInfo.InvariantCulture, Resources.ResourceManager.GetString("ApplicationRegistry_WcfSystemPropertyParser_BadCustomSoapHeader"), new object[2] { soapHeaderTypePropertyName, text }), (Exception)ex3);
				}
				catch (ArgumentException ex4)
				{
					throw new InvalidMetadataPropertyException(string.Format(CultureInfo.InvariantCulture, Resources.ResourceManager.GetString("ApplicationRegistry_WcfSystemPropertyParser_BadCustomSoapHeader"), new object[2] { soapHeaderTypePropertyName, text }), (Exception)ex4);
				}
				if (!type.IsSubclassOf(typeof(MessageHeader)))
				{
					throw new InvalidMetadataPropertyException(string.Format(CultureInfo.InvariantCulture, Resources.ResourceManager.GetString("ApplicationRegistry_WcfSystemPropertyParser_IncorrectMessageHeaderExtendedType"), new object[3]
					{
						soapHeaderTypePropertyName,
						type,
						typeof(MessageHeader)
					}));
				}
				return type;
			}
			throw new InvalidMetadataPropertyException(string.Format(CultureInfo.InvariantCulture, Resources.ResourceManager.GetString("ApplicationRegistry_WcfSystemPropertyParser_InvalidSoapHeaderPropertyValue"), new object[1] { soapHeaderTypePropertyName }));
		}
		return null;
	}

	internal static Type GetType(INamedPropertyDictionary properties, string propertyName)
	{
		//IL_009b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0157: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0213: Unknown result type (might be due to invalid IL or missing references)
		//IL_0267: Unknown result type (might be due to invalid IL or missing references)
		if (properties == null)
		{
			throw new ArgumentNullException("properties");
		}
		if (string.IsNullOrEmpty(propertyName))
		{
			throw new ArgumentNullException("propertyName");
		}
		object obj = ((IReadOnlyDictionary<string, object>)(object)properties)[propertyName];
		if (obj is string typeName)
		{
			try
			{
				return Type.GetType(typeName, throwOnError: true);
			}
			catch (TypeLoadException ex)
			{
				ULS.SendTraceTag(1630893164u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Unexpected, ex.ToString());
				ULS.SendExceptionTag(1630893165u, ULSCat.msoulscat_SPS_BusinessData, ex);
				throw new InvalidMetadataPropertyException(string.Format(CultureInfo.InvariantCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Exception_WcfSystemPropertyParser_cs4"), new object[2] { propertyName, obj }));
			}
			catch (FileNotFoundException ex2)
			{
				ULS.SendTraceTag(1630893166u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Unexpected, ex2.ToString());
				ULS.SendExceptionTag(1630893167u, ULSCat.msoulscat_SPS_BusinessData, ex2);
				throw new InvalidMetadataPropertyException(string.Format(CultureInfo.InvariantCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Exception_WcfSystemPropertyParser_cs4"), new object[2] { propertyName, obj }));
			}
			catch (FileLoadException ex3)
			{
				ULS.SendTraceTag(1630893168u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Unexpected, ex3.ToString());
				ULS.SendExceptionTag(1630893169u, ULSCat.msoulscat_SPS_BusinessData, ex3);
				throw new InvalidMetadataPropertyException(string.Format(CultureInfo.InvariantCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Exception_WcfSystemPropertyParser_cs4"), new object[2] { propertyName, obj }));
			}
			catch (BadImageFormatException ex4)
			{
				ULS.SendTraceTag(1630893170u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Unexpected, ex4.ToString());
				ULS.SendExceptionTag(1630893171u, ULSCat.msoulscat_SPS_BusinessData, ex4);
				throw new InvalidMetadataPropertyException(string.Format(CultureInfo.InvariantCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Exception_WcfSystemPropertyParser_cs4"), new object[2] { propertyName, obj }));
			}
			catch (ArgumentException ex5)
			{
				ULS.SendTraceTag(1630893172u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Unexpected, ex5.ToString());
				ULS.SendExceptionTag(1630893173u, ULSCat.msoulscat_SPS_BusinessData, ex5);
				throw new InvalidMetadataPropertyException(string.Format(CultureInfo.InvariantCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Exception_WcfSystemPropertyParser_cs4"), new object[2] { propertyName, obj }));
			}
		}
		ULS.SendTraceTag(1630893174u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Unexpected, "Property " + propertyName + " was not a string");
		throw new InvalidMetadataPropertyException(string.Format(CultureInfo.InvariantCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Exception_WcfSystemPropertyParser_cs4"), new object[2] { propertyName, obj }));
	}

	internal static FieldInfo GetField(INamedPropertyDictionary properties, string propertyName, Type type)
	{
		//IL_0132: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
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
		object obj = ((IReadOnlyDictionary<string, object>)(object)properties)[propertyName];
		if (obj is string text)
		{
			FieldInfo field = type.GetField(text);
			if (field != null)
			{
				return field;
			}
			ULS.SendTraceTag(1630893175u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Unexpected, string.Concat("Did not find field '", text, "' in type '", type, "'"));
			throw new InvalidMetadataPropertyException(string.Format(CultureInfo.InvariantCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Exception_WcfSystemPropertyParser_cs4"), new object[2] { propertyName, obj }));
		}
		ULS.SendTraceTag(1630893176u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Unexpected, "Property " + propertyName + " was not a string");
		ULS.SendTraceTag(1630893177u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, "");
		throw new InvalidMetadataPropertyException(string.Format(CultureInfo.InvariantCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Exception_WcfSystemPropertyParser_cs4"), new object[2] { propertyName, obj }));
	}

	internal static string GetString(INamedPropertyDictionary properties, string propertyName)
	{
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		if (properties == null)
		{
			throw new ArgumentNullException("properties");
		}
		if (string.IsNullOrEmpty(propertyName))
		{
			throw new ArgumentNullException("propertyName");
		}
		object obj = ((IReadOnlyDictionary<string, object>)(object)properties)[propertyName];
		if (obj is string result)
		{
			return result;
		}
		throw new InvalidMetadataPropertyException(string.Format(CultureInfo.InvariantCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Exception_WcfSystemPropertyParser_cs4"), new object[2] { propertyName, obj }));
	}

	internal static bool GetBoolean(INamedPropertyDictionary properties, string propertyName, bool defaultValue)
	{
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		if (properties == null)
		{
			throw new ArgumentNullException("properties");
		}
		if (string.IsNullOrEmpty(propertyName))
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
				throw new InvalidMetadataPropertyException(string.Format(CultureInfo.InvariantCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Exception_WcfSystemPropertyParser_cs1"), new object[2] { propertyName, obj }));
			}
		}
		return result;
	}

	internal static bool IsIgnoreCertificateErrors(INamedPropertyDictionary lobSystemProperties)
	{
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		if (lobSystemProperties == null)
		{
			throw new ArgumentNullException("lobSystemProperties");
		}
		string text = "IgnoreCertificateErrors";
		bool result = false;
		if (((IReadOnlyDictionary<string, object>)(object)lobSystemProperties).ContainsKey(text))
		{
			object obj = ((IReadOnlyDictionary<string, object>)(object)lobSystemProperties)[text];
			try
			{
				result = (bool)obj;
			}
			catch (InvalidCastException)
			{
				throw new InvalidMetadataPropertyException(string.Format(CultureInfo.InvariantCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Exception_WcfSystemPropertyParser_cs1"), new object[2] { text, obj }));
			}
		}
		return result;
	}

	private static Type GetWcfClientBaseTypeInternal(string clientBaseTypePropertyName, INamedPropertyDictionary lobSystemProperties, Assembly assembly)
	{
		//IL_0098: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_012e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0204: Unknown result type (might be due to invalid IL or missing references)
		//IL_01cd: Unknown result type (might be due to invalid IL or missing references)
		if (lobSystemProperties == null)
		{
			throw new ArgumentNullException("lobSystemProperties");
		}
		if (string.IsNullOrEmpty(clientBaseTypePropertyName))
		{
			throw new ArgumentNullException("clientBaseTypePropertyName");
		}
		string text = null;
		Type type = null;
		if (((IReadOnlyDictionary<string, object>)(object)lobSystemProperties).ContainsKey(clientBaseTypePropertyName))
		{
			object obj = ((IReadOnlyDictionary<string, object>)(object)lobSystemProperties)[clientBaseTypePropertyName];
			if (!(obj is string text2))
			{
				throw new InvalidMetadataPropertyException(string.Format(CultureInfo.InvariantCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Exception_WcfSystemPropertyParser_cs7"), new object[2] { "WebServiceProxyType", obj }));
			}
			text = text2.Trim();
			try
			{
				type = ((!(assembly == null)) ? assembly.GetType(text, throwOnError: true) : Type.GetType(text, throwOnError: true));
			}
			catch (TypeLoadException ex)
			{
				throw new InvalidMetadataPropertyException(string.Format(CultureInfo.InvariantCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Exception_WcfSystemPropertyParser_cs6"), new object[1] { obj }), (Exception)ex);
			}
			catch (FileNotFoundException ex2)
			{
				throw new InvalidMetadataPropertyException(string.Format(CultureInfo.InvariantCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Exception_WcfSystemPropertyParser_cs6"), new object[1] { obj }), (Exception)ex2);
			}
			catch (FileLoadException ex3)
			{
				throw new InvalidMetadataPropertyException(string.Format(CultureInfo.InvariantCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Exception_WcfSystemPropertyParser_cs6"), new object[1] { obj }), (Exception)ex3);
			}
			catch (ArgumentException ex4)
			{
				throw new InvalidMetadataPropertyException(string.Format(CultureInfo.InvariantCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Exception_WcfSystemPropertyParser_cs6"), new object[1] { obj }), (Exception)ex4);
			}
			Type baseType = type.BaseType;
			if (!baseType.IsGenericType || (baseType.GetGenericTypeDefinition() != typeof(ClientBase<>) && baseType.GetGenericTypeDefinition() != typeof(BdcClientBase<>)))
			{
				ULS.SendTraceTag(1630893160u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Unexpected, string.Concat("Clientbase type was not of type '", typeof(ClientBase<>), "'"));
				throw new InvalidMetadataPropertyException(string.Format(CultureInfo.InvariantCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Exception_WcfSystemPropertyParser_cs8"), new object[1] { type }));
			}
		}
		return type;
	}
}
