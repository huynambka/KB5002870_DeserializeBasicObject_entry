using System;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.Marketplace
{
	// Token: 0x02001CC0 RID: 7360
	internal abstract class OfficeExtensionSettingsBase
	{
		// Token: 0x17005892 RID: 22674
		// (get) Token: 0x060123A0 RID: 74656 RVA: 0x007018FA File Offset: 0x006FFAFA
		// (set) Token: 0x060123A1 RID: 74657 RVA: 0x0070192C File Offset: 0x006FFB2C
		internal bool AllowOfficeExtensionsFromMarketplace
		{
			get
			{
				if (this.allowOfficeExtensionsFromMarketplace == null)
				{
					this.allowOfficeExtensionsFromMarketplace = new bool?(this.GetBooleanProperty("__AllowStoreOE", true));
				}
				return this.allowOfficeExtensionsFromMarketplace.Value;
			}
			set
			{
				this.SetProperty("__AllowStoreOE", value);
				ULS.SendTraceTag(2213470U, ULSCat.msoulscat_WSS_AppMarketplace, ULSTraceLevel.Medium, "Successfully set AllowOfficeExtensionFromStore to {0}.", new object[] { value });
			}
		}

		// Token: 0x060123A2 RID: 74658
		protected abstract bool GetBooleanProperty(string propertyName, bool defaultValue);

		// Token: 0x060123A3 RID: 74659
		protected abstract void SetProperty(string propertyName, bool value);

		// Token: 0x060123A4 RID: 74660 RVA: 0x0070196C File Offset: 0x006FFB6C
		internal static OfficeExtensionSettingsBase GetOfficeStoreSetting(SPWeb clientWeb)
		{
			if (clientWeb == null)
			{
				throw new ArgumentNullException("clientWeb");
			}
			if (clientWeb.Site.SiteSubscription == null)
			{
				return OfficeExtensionSettingsBase.GetOfficeStoreSetting(clientWeb.Site.WebApplication);
			}
			return new TenantOfficeExtensionSettings(clientWeb.Site.SiteSubscription);
		}

		// Token: 0x060123A5 RID: 74661 RVA: 0x007019AA File Offset: 0x006FFBAA
		internal static OfficeExtensionSettingsBase GetOfficeStoreSetting(SPWebApplication webApplication)
		{
			return new OfficeExtensionSettings(webApplication);
		}

		// Token: 0x0400BD7F RID: 48511
		private const string AllowStoreOEPropertyName = "__AllowStoreOE";

		// Token: 0x0400BD80 RID: 48512
		private bool? allowOfficeExtensionsFromMarketplace = null;
	}
}
