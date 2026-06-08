using System;
using System.Globalization;
using Microsoft.Office.Access.Services.Host;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Administration;

namespace Microsoft.Office.Access.Services.MossHost;

internal static class SecureStoreFactory
{
	internal static ISecureStoreManager Create(LoginType loginType)
	{
		return Create(loginType, null);
	}

	internal static ISecureStoreManager Create(LoginType loginType, AccessServicesWebServiceApplication application)
	{
		SPServiceContext secureStoreContext = GetSecureStoreContext(loginType, application);
		return new SecureStoreManager(loginType, secureStoreContext);
	}

	private static SPServiceContext GetSecureStoreContext(LoginType loginType, AccessServicesWebServiceApplication application)
	{
		switch (loginType)
		{
		case LoginType.ApplicationLogin:
		case LoginType.LocalDBApplicationLogin:
		case LoginType.WindowsAzureServerLogin:
			return SPServiceContext.GetContext(SPServiceApplicationProxyGroup.Default, SPServiceContext.Current.SiteSubscriptionId);
		case LoginType.ServerLogin:
		case LoginType.StorageAccountLogon:
			if (!((SPPersistedObject)(object)application != (SPPersistedObject)null))
			{
				return SPServiceContext.GetContext(((SPServiceApplication)AccessServicesWebServiceApplication.Local).ServiceApplicationProxyGroup, SPSiteSubscriptionIdentifier.Default);
			}
			return SPServiceContext.GetContext(((SPServiceApplication)application).ServiceApplicationProxyGroup, SPSiteSubscriptionIdentifier.Default);
		default:
			throw new ArgumentException(string.Format(CultureInfo.InvariantCulture, "Secure Login Type '{0}' does not exist", new object[1] { loginType.ToString() }));
		}
	}
}
