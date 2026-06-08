using System;
using System.Globalization;
using System.IO;
using System.Reflection;
using Microsoft.BusinessData.Infrastructure.SecureStore;
using Microsoft.Office.SecureStoreService.Server;
using Microsoft.Office.Server.ApplicationRegistry.MetadataModel;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Portal.WebControls;

namespace Microsoft.Office.Server.ApplicationRegistry.Infrastructure;

[Obsolete("O12 Application Registry API is deprecated. Please use BusinessData.", false)]
internal static class LobSystemInstancePropertyParser
{
	internal static string GetSsoProviderTypeName(NamedPropertyDictionary lobSystemInstanceProperties, string ssoProviderImplementationPropertyName)
	{
		if (lobSystemInstanceProperties == null)
		{
			throw new ArgumentNullException("lobSystemInstanceProperties");
		}
		if (lobSystemInstanceProperties.ContainsKey(ssoProviderImplementationPropertyName))
		{
			object obj = lobSystemInstanceProperties[ssoProviderImplementationPropertyName];
			if (obj != null && obj is string)
			{
				return (string)obj;
			}
			throw new InvalidMetadataPropertyException(ssoProviderImplementationPropertyName, StringResourceManager.GetString((LocStringId)8719), typeof(LobSystemInstance));
		}
		return typeof(SecureStoreProvider).AssemblyQualifiedName;
	}

	internal static ISecureStoreProvider GetSsoProvider(string ssoProviderTypeName)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Expected O, but got Unknown
		//IL_00d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00db: Expected O, but got Unknown
		if (string.IsNullOrEmpty(ssoProviderTypeName))
		{
			return (ISecureStoreProvider)new SecureStoreProvider();
		}
		Type type = null;
		try
		{
			type = Type.GetType(ssoProviderTypeName, throwOnError: true);
		}
		catch (TypeLoadException inner)
		{
			throw new InvalidMetadataPropertyException(string.Format(CultureInfo.CurrentCulture, StringResourceManager.GetString((LocStringId)8712), new object[1] { ssoProviderTypeName }), inner);
		}
		catch (FileNotFoundException inner2)
		{
			throw new InvalidMetadataPropertyException(string.Format(CultureInfo.CurrentCulture, StringResourceManager.GetString((LocStringId)8712), new object[1] { ssoProviderTypeName }), inner2);
		}
		catch (FileLoadException inner3)
		{
			throw new InvalidMetadataPropertyException(string.Format(CultureInfo.CurrentCulture, StringResourceManager.GetString((LocStringId)8712), new object[1] { ssoProviderTypeName }), inner3);
		}
		catch (ArgumentException inner4)
		{
			throw new InvalidMetadataPropertyException(string.Format(CultureInfo.CurrentCulture, StringResourceManager.GetString((LocStringId)8712), new object[1] { ssoProviderTypeName }), inner4);
		}
		ISecureStoreProvider val = null;
		try
		{
			return (ISecureStoreProvider)Activator.CreateInstance(type);
		}
		catch (InvalidCastException inner5)
		{
			throw new InvalidMetadataPropertyException(string.Format(CultureInfo.CurrentCulture, StringResourceManager.GetString((LocStringId)8714), new object[1] { ssoProviderTypeName }), inner5);
		}
		catch (MissingMethodException inner6)
		{
			throw new InvalidMetadataPropertyException(string.Format(CultureInfo.CurrentCulture, StringResourceManager.GetString((LocStringId)8714), new object[1] { ssoProviderTypeName }), inner6);
		}
		catch (TargetInvocationException ex)
		{
			if (PortalLog.ShouldLog(PortalLogLevel.Critical, ULSCat.msoulscat_SPS_BusinessData))
			{
				PortalLog.LogStringTag(925986660u, ULSCat.msoulscat_SPS_BusinessData, "Error while instantiating SSO Provider Type: " + type.AssemblyQualifiedName);
				Exception ex2 = ex;
				int num = 1;
				while (ex2 != null)
				{
					PortalLog.LogStringTag(925986661u, ULSCat.msoulscat_SPS_BusinessData, "Inner exception " + num + ": ");
					PortalLog.LogStringTag(925986662u, ULSCat.msoulscat_SPS_BusinessData, ex2.ToString());
					ex2 = ex2.InnerException;
					num = checked(num + 1);
				}
			}
			throw ex.InnerException;
		}
	}

	internal static ISecureStoreProvider GetSsoProvider(NamedPropertyDictionary lobSystemInstanceProperties, string ssoProviderImplementationPropertyName)
	{
		if (lobSystemInstanceProperties == null)
		{
			throw new ArgumentNullException("lobSystemInstanceProperties");
		}
		string ssoProviderTypeName = GetSsoProviderTypeName(lobSystemInstanceProperties, ssoProviderImplementationPropertyName);
		return GetSsoProvider(ssoProviderTypeName);
	}

	internal static string GetSsoApplicationId(NamedPropertyDictionary lobSystemInstanceProperties, string ssoApplicationIdPropertyName)
	{
		if (lobSystemInstanceProperties == null)
		{
			throw new ArgumentNullException("lobSystemInstanceProperties");
		}
		string text = null;
		if (lobSystemInstanceProperties.ContainsKey(ssoApplicationIdPropertyName))
		{
			object obj = lobSystemInstanceProperties[ssoApplicationIdPropertyName];
			if (obj != null && obj is string)
			{
				return (string)obj;
			}
			throw new InvalidMetadataPropertyException(ssoApplicationIdPropertyName, StringResourceManager.GetString((LocStringId)8719), typeof(LobSystemInstance));
		}
		throw new MissingMetadataPropertyException(string.Format(CultureInfo.CurrentCulture, StringResourceManager.GetString((LocStringId)8713), new object[1] { ssoApplicationIdPropertyName }));
	}
}
