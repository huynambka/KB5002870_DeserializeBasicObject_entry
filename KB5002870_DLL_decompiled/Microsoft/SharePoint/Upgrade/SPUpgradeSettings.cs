using System.Runtime.InteropServices;
using System.Security.Permissions;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Upgrade;

[Guid("21B1343C-1AD7-44fe-B513-6863B1B994C5")]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
internal class SPUpgradeSettings : SPPersistedObject
{
	[Persisted]
	private bool m_needToVisualUpgradeWebs;

	[Persisted]
	private bool m_reghostOnUpgrade;

	[Persisted]
	private SiteLockModifier m_upgradeSiteLockType = SiteLockModifier.ReadOnly;

	internal bool NeedToVisualUpgradeWebs
	{
		get
		{
			return m_needToVisualUpgradeWebs;
		}
		set
		{
			m_needToVisualUpgradeWebs = value;
		}
	}

	internal bool ReghostOnUpgrade
	{
		get
		{
			return m_reghostOnUpgrade;
		}
		set
		{
			m_reghostOnUpgrade = value;
		}
	}

	internal SiteLockModifier UpgradeSiteLockType
	{
		get
		{
			return m_upgradeSiteLockType;
		}
		set
		{
			m_upgradeSiteLockType = value;
		}
	}

	public SPUpgradeSettings()
	{
	}

	internal SPUpgradeSettings(SPFarm farm)
		: base(string.Empty, farm)
	{
	}
}
