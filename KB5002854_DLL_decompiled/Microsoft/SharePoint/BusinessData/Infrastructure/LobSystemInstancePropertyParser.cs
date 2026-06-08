using System;
using System.Globalization;
using System.IO;
using System.Reflection;
using Microsoft.BusinessData;
using Microsoft.BusinessData.Infrastructure.Collections;
using Microsoft.BusinessData.Infrastructure.SecureStore;
using Microsoft.BusinessData.MetadataModel;
using Microsoft.BusinessData.MetadataModel.Collections;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.BusinessData.Infrastructure;

internal static class LobSystemInstancePropertyParser
{
	internal static string GetSsoProviderTypeName(INamedPropertyDictionary lobSystemInstanceProperties, string ssoProviderImplementationPropertyName)
	{
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		if (lobSystemInstanceProperties == null)
		{
			throw new ArgumentNullException("lobSystemInstanceProperties");
		}
		if (((IReadOnlyDictionary<string, object>)(object)lobSystemInstanceProperties).ContainsKey(ssoProviderImplementationPropertyName))
		{
			if (((IReadOnlyDictionary<string, object>)(object)lobSystemInstanceProperties)[ssoProviderImplementationPropertyName] is string text)
			{
				return text.Trim();
			}
			throw new InvalidMetadataPropertyException(ssoProviderImplementationPropertyName, Resources.ResourceManager.GetString("ApplicationRegistry_MetadataException_Unknown"), typeof(ILobSystemInstance), ExceptionHelper.Instance);
		}
		throw new MissingMetadataPropertyException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_LobSystemInstancePropertyParser_MissingProperty"), new object[1] { ssoProviderImplementationPropertyName }));
	}

	internal static ISecureStoreProvider GetSsoProvider(string ssoProviderTypeName)
	{
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_008b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_0154: Unknown result type (might be due to invalid IL or missing references)
		//IL_0186: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_010e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0115: Expected O, but got Unknown
		if (string.IsNullOrEmpty(ssoProviderTypeName))
		{
			throw new InvalidMetadataPropertyException(Resources.ResourceManager.GetString("ApplicationRegistry_LobSystemInstancePropertyParser_BadSsoProviderName"));
		}
		Type type = null;
		try
		{
			type = Type.GetType(ssoProviderTypeName.Trim(), throwOnError: true);
		}
		catch (TypeLoadException ex)
		{
			throw new InvalidMetadataPropertyException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_LobSystemInstancePropertyParser_BadSsoProviderName"), new object[1] { ssoProviderTypeName }), (Exception)ex);
		}
		catch (FileNotFoundException ex2)
		{
			throw new InvalidMetadataPropertyException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_LobSystemInstancePropertyParser_BadSsoProviderName"), new object[1] { ssoProviderTypeName }), (Exception)ex2);
		}
		catch (FileLoadException ex3)
		{
			throw new InvalidMetadataPropertyException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_LobSystemInstancePropertyParser_BadSsoProviderName"), new object[1] { ssoProviderTypeName }), (Exception)ex3);
		}
		catch (ArgumentException ex4)
		{
			throw new InvalidMetadataPropertyException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_LobSystemInstancePropertyParser_BadSsoProviderName"), new object[1] { ssoProviderTypeName }), (Exception)ex4);
		}
		ISecureStoreProvider val = null;
		try
		{
			using (new SPMonitoredScope("WindowsAuthenticator.GetSsoProvider: Create SSO Provider: ssoProviderType : " + type))
			{
				return (ISecureStoreProvider)Activator.CreateInstance(type);
			}
		}
		catch (InvalidCastException ex5)
		{
			throw new InvalidMetadataPropertyException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_LobSystemInstancePropertyParser_SsoProviderNotISsoProvider"), new object[1] { ssoProviderTypeName }), (Exception)ex5);
		}
		catch (MissingMethodException ex6)
		{
			throw new InvalidMetadataPropertyException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_LobSystemInstancePropertyParser_SsoProviderNotISsoProvider"), new object[1] { ssoProviderTypeName }), (Exception)ex6);
		}
		catch (TargetInvocationException ex7)
		{
			ULS.SendTraceTag(1667315764u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Unexpected, "Error while instantiating SSO Provider Type: " + type.AssemblyQualifiedName);
			Exception ex8 = ex7;
			int num = 1;
			while (ex8 != null)
			{
				ULS.SendTraceTag(1667315765u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Unexpected, "Inner exception " + num + ": ");
				ULS.SendTraceTag(1667315766u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Unexpected, ex8.ToString());
				ex8 = ex8.InnerException;
				num++;
			}
			throw ex7.InnerException;
		}
	}

	internal static ISecureStoreProvider GetSsoProvider(INamedPropertyDictionary lobSystemInstanceProperties, string ssoProviderImplementationPropertyName)
	{
		if (lobSystemInstanceProperties == null)
		{
			throw new ArgumentNullException("lobSystemInstanceProperties");
		}
		string ssoProviderTypeName = GetSsoProviderTypeName(lobSystemInstanceProperties, ssoProviderImplementationPropertyName);
		return GetSsoProvider(ssoProviderTypeName);
	}

	internal static string GetSsoApplicationId(INamedPropertyDictionary lobSystemInstanceProperties, string ssoApplicationIdPropertyName)
	{
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		if (lobSystemInstanceProperties == null)
		{
			throw new ArgumentNullException("lobSystemInstanceProperties");
		}
		string text = null;
		if (((IReadOnlyDictionary<string, object>)(object)lobSystemInstanceProperties).ContainsKey(ssoApplicationIdPropertyName))
		{
			if (((IReadOnlyDictionary<string, object>)(object)lobSystemInstanceProperties)[ssoApplicationIdPropertyName] is string text2)
			{
				return text2.Trim();
			}
			throw new InvalidMetadataPropertyException(ssoApplicationIdPropertyName, Resources.ResourceManager.GetString("ApplicationRegistry_MetadataException_Unknown"), typeof(ILobSystemInstance), ExceptionHelper.Instance);
		}
		throw new MissingMetadataPropertyException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_LobSystemInstancePropertyParser_MissingProperty"), new object[1] { ssoApplicationIdPropertyName }));
	}
}
