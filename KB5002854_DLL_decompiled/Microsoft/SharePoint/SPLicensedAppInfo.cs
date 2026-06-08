using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint;

[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
internal sealed class SPLicensedAppInfo
{
	internal Guid TenantId { get; private set; }

	internal Guid ProductId { get; private set; }

	internal string AppName { get; private set; }

	internal Uri IconUrl { get; private set; }

	internal string ProviderName { get; private set; }

	internal SPLicensedAppInfo(string appName, Guid tenantId, Guid productId)
	{
		AppName = appName;
		TenantId = tenantId;
		ProductId = productId;
	}

	internal SPLicensedAppInfo(string appName, Guid tenantId, Guid productId, Uri iconUrl, string providerName)
	{
		AppName = appName;
		TenantId = tenantId;
		ProductId = productId;
		IconUrl = iconUrl;
		ProviderName = providerName;
	}
}
