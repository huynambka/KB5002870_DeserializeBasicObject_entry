using System;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.Marketplace;

internal abstract class OfficeExtensionSettingsBase
{
	private const string AllowStoreOEPropertyName = "__AllowStoreOE";

	private bool? allowOfficeExtensionsFromMarketplace = null;

	internal bool AllowOfficeExtensionsFromMarketplace
	{
		get
		{
			if (!allowOfficeExtensionsFromMarketplace.HasValue)
			{
				allowOfficeExtensionsFromMarketplace = GetBooleanProperty("__AllowStoreOE", defaultValue: true);
			}
			return allowOfficeExtensionsFromMarketplace.Value;
		}
		set
		{
			SetProperty("__AllowStoreOE", value);
			ULS.SendTraceTag(2213470u, ULSCat.msoulscat_WSS_AppMarketplace, ULSTraceLevel.Medium, "Successfully set AllowOfficeExtensionFromStore to {0}.", value);
		}
	}

	protected abstract bool GetBooleanProperty(string propertyName, bool defaultValue);

	protected abstract void SetProperty(string propertyName, bool value);

	internal static OfficeExtensionSettingsBase GetOfficeStoreSetting(SPWeb clientWeb)
	{
		if (clientWeb == null)
		{
			throw new ArgumentNullException("clientWeb");
		}
		if (clientWeb.Site.SiteSubscription == null)
		{
			return GetOfficeStoreSetting(clientWeb.Site.WebApplication);
		}
		return new TenantOfficeExtensionSettings(clientWeb.Site.SiteSubscription);
	}

	internal static OfficeExtensionSettingsBase GetOfficeStoreSetting(SPWebApplication webApplication)
	{
		return new OfficeExtensionSettings(webApplication);
	}
}
