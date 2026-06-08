using System;

namespace Microsoft.SharePoint.Administration;

internal class SPWnsConfigurationSettingsProvider : ISPWnsConfigurationSettingsProvider
{
	private Guid m_wnsSettingsId;

	public ISPWnsConfigurationSettings Settings => SPFarm.LocalOrThrow.GetObject(m_wnsSettingsId) as SPWnsConfigurationSettings;

	internal SPWnsConfigurationSettingsProvider(Guid wnsSettingsId)
	{
		m_wnsSettingsId = wnsSettingsId;
	}
}
