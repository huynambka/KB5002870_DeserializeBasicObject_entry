using System;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x0200174B RID: 5963
	internal class SPWnsConfigurationSettingsProvider : ISPWnsConfigurationSettingsProvider
	{
		// Token: 0x0600F6E2 RID: 63202 RVA: 0x0060620B File Offset: 0x0060440B
		internal SPWnsConfigurationSettingsProvider(Guid wnsSettingsId)
		{
			this.m_wnsSettingsId = wnsSettingsId;
		}

		// Token: 0x17004C49 RID: 19529
		// (get) Token: 0x0600F6E3 RID: 63203 RVA: 0x0060621A File Offset: 0x0060441A
		public ISPWnsConfigurationSettings Settings
		{
			get
			{
				return SPFarm.LocalOrThrow.GetObject(this.m_wnsSettingsId) as SPWnsConfigurationSettings;
			}
		}

		// Token: 0x04009970 RID: 39280
		private Guid m_wnsSettingsId;
	}
}
