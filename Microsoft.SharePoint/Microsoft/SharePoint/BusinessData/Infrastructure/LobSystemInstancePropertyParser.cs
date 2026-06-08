using System;
using System.Globalization;
using System.IO;
using System.Reflection;
using Microsoft.BusinessData;
using Microsoft.BusinessData.Infrastructure.SecureStore;
using Microsoft.BusinessData.MetadataModel;
using Microsoft.BusinessData.MetadataModel.Collections;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.BusinessData.Infrastructure
{
	// Token: 0x02003612 RID: 13842
	internal static class LobSystemInstancePropertyParser
	{
		// Token: 0x0602032D RID: 131885 RVA: 0x00B282D0 File Offset: 0x00B264D0
		internal static string GetSsoProviderTypeName(INamedPropertyDictionary lobSystemInstanceProperties, string ssoProviderImplementationPropertyName)
		{
			if (lobSystemInstanceProperties == null)
			{
				throw new ArgumentNullException("lobSystemInstanceProperties");
			}
			if (!lobSystemInstanceProperties.ContainsKey(ssoProviderImplementationPropertyName))
			{
				throw new MissingMetadataPropertyException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_LobSystemInstancePropertyParser_MissingProperty"), new object[] { ssoProviderImplementationPropertyName }));
			}
			string text = lobSystemInstanceProperties[ssoProviderImplementationPropertyName] as string;
			if (text != null)
			{
				return text.Trim();
			}
			throw new InvalidMetadataPropertyException(ssoProviderImplementationPropertyName, Resources.ResourceManager.GetString("ApplicationRegistry_MetadataException_Unknown"), typeof(ILobSystemInstance), ExceptionHelper.Instance);
		}

		// Token: 0x0602032E RID: 131886 RVA: 0x00B2835C File Offset: 0x00B2655C
		internal static ISecureStoreProvider GetSsoProvider(string ssoProviderTypeName)
		{
			if (string.IsNullOrEmpty(ssoProviderTypeName))
			{
				throw new InvalidMetadataPropertyException(Resources.ResourceManager.GetString("ApplicationRegistry_LobSystemInstancePropertyParser_BadSsoProviderName"));
			}
			Type type = null;
			try
			{
				type = Type.GetType(ssoProviderTypeName.Trim(), true);
			}
			catch (TypeLoadException ex)
			{
				throw new InvalidMetadataPropertyException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_LobSystemInstancePropertyParser_BadSsoProviderName"), new object[] { ssoProviderTypeName }), ex);
			}
			catch (FileNotFoundException ex2)
			{
				throw new InvalidMetadataPropertyException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_LobSystemInstancePropertyParser_BadSsoProviderName"), new object[] { ssoProviderTypeName }), ex2);
			}
			catch (FileLoadException ex3)
			{
				throw new InvalidMetadataPropertyException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_LobSystemInstancePropertyParser_BadSsoProviderName"), new object[] { ssoProviderTypeName }), ex3);
			}
			catch (ArgumentException ex4)
			{
				throw new InvalidMetadataPropertyException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_LobSystemInstancePropertyParser_BadSsoProviderName"), new object[] { ssoProviderTypeName }), ex4);
			}
			ISecureStoreProvider secureStoreProvider = null;
			try
			{
				using (new SPMonitoredScope("WindowsAuthenticator.GetSsoProvider: Create SSO Provider: ssoProviderType : " + type))
				{
					secureStoreProvider = (ISecureStoreProvider)Activator.CreateInstance(type);
				}
			}
			catch (InvalidCastException ex5)
			{
				throw new InvalidMetadataPropertyException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_LobSystemInstancePropertyParser_SsoProviderNotISsoProvider"), new object[] { ssoProviderTypeName }), ex5);
			}
			catch (MissingMethodException ex6)
			{
				throw new InvalidMetadataPropertyException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_LobSystemInstancePropertyParser_SsoProviderNotISsoProvider"), new object[] { ssoProviderTypeName }), ex6);
			}
			catch (TargetInvocationException ex7)
			{
				ULS.SendTraceTag(1667315764U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Unexpected, "Error while instantiating SSO Provider Type: " + type.AssemblyQualifiedName);
				Exception ex8 = ex7;
				int num = 1;
				while (ex8 != null)
				{
					ULS.SendTraceTag(1667315765U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Unexpected, "Inner exception " + num + ": ");
					ULS.SendTraceTag(1667315766U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Unexpected, ex8.ToString());
					ex8 = ex8.InnerException;
					num++;
				}
				throw ex7.InnerException;
			}
			return secureStoreProvider;
		}

		// Token: 0x0602032F RID: 131887 RVA: 0x00B285E4 File Offset: 0x00B267E4
		internal static ISecureStoreProvider GetSsoProvider(INamedPropertyDictionary lobSystemInstanceProperties, string ssoProviderImplementationPropertyName)
		{
			if (lobSystemInstanceProperties == null)
			{
				throw new ArgumentNullException("lobSystemInstanceProperties");
			}
			string ssoProviderTypeName = LobSystemInstancePropertyParser.GetSsoProviderTypeName(lobSystemInstanceProperties, ssoProviderImplementationPropertyName);
			return LobSystemInstancePropertyParser.GetSsoProvider(ssoProviderTypeName);
		}

		// Token: 0x06020330 RID: 131888 RVA: 0x00B28610 File Offset: 0x00B26810
		internal static string GetSsoApplicationId(INamedPropertyDictionary lobSystemInstanceProperties, string ssoApplicationIdPropertyName)
		{
			if (lobSystemInstanceProperties == null)
			{
				throw new ArgumentNullException("lobSystemInstanceProperties");
			}
			if (!lobSystemInstanceProperties.ContainsKey(ssoApplicationIdPropertyName))
			{
				throw new MissingMetadataPropertyException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_LobSystemInstancePropertyParser_MissingProperty"), new object[] { ssoApplicationIdPropertyName }));
			}
			string text = lobSystemInstanceProperties[ssoApplicationIdPropertyName] as string;
			if (text != null)
			{
				return text.Trim();
			}
			throw new InvalidMetadataPropertyException(ssoApplicationIdPropertyName, Resources.ResourceManager.GetString("ApplicationRegistry_MetadataException_Unknown"), typeof(ILobSystemInstance), ExceptionHelper.Instance);
		}
	}
}
