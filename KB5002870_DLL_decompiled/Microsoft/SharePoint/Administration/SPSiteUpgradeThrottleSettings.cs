using System.Runtime.InteropServices;
using System.Security.Permissions;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration;

[Guid("AD8AF3F0-9AA0-4682-B432-37865AA8C73E")]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class SPSiteUpgradeThrottleSettings : SPPersistedObject
{
	[Persisted]
	private uint m_AppPoolConcurrentUpgradeSessionLimit = 5u;

	[Persisted]
	private uint m_UsageStorageLimit = 10u;

	[Persisted]
	private uint m_SubwebCountLimit = 10u;

	public uint AppPoolConcurrentUpgradeSessionLimit
	{
		get
		{
			return m_AppPoolConcurrentUpgradeSessionLimit;
		}
		set
		{
			if (value > int.MaxValue)
			{
				value = 2147483647u;
			}
			m_AppPoolConcurrentUpgradeSessionLimit = value;
			ULS.SendTraceTag(1360674u, ULSCat.msoulscat_WSS_Upgrade, ULSTraceLevel.High, "Setting AppPoolConcurrentUpgradeSessionLimit to {0}", value);
		}
	}

	public uint UsageStorageLimit
	{
		get
		{
			return m_UsageStorageLimit;
		}
		set
		{
			if (value > int.MaxValue)
			{
				value = 2147483647u;
			}
			m_UsageStorageLimit = value;
			ULS.SendTraceTag(1360675u, ULSCat.msoulscat_WSS_Upgrade, ULSTraceLevel.High, "Setting UsageStorageLimit to {0}", value);
		}
	}

	public uint SubwebCountLimit
	{
		get
		{
			return m_SubwebCountLimit;
		}
		set
		{
			if (value > int.MaxValue)
			{
				value = 2147483647u;
			}
			m_SubwebCountLimit = value;
			ULS.SendTraceTag(1360704u, ULSCat.msoulscat_WSS_Upgrade, ULSTraceLevel.High, "Setting SubwebCountLimit to {0}", value);
		}
	}

	public SPSiteUpgradeThrottleSettings()
	{
	}

	internal SPSiteUpgradeThrottleSettings(SPPersistedObject parent)
		: base(string.Empty, parent)
	{
	}

	public bool CanUpgradeInProcess(SPSite site)
	{
		if (site.Usage.Storage <= UsageStorageLimit * 1024 * 1024 && site.AllWebs.Count <= SubwebCountLimit)
		{
			return site.WebApplication.UseLatestDatabaseSchema;
		}
		return false;
	}

	internal static SPSiteUpgradeThrottleSettings EnsureDefaultSettings(SPPersistedObject parent)
	{
		if (parent != null)
		{
			SPSiteUpgradeThrottleSettings sPSiteUpgradeThrottleSettings = new SPSiteUpgradeThrottleSettings(parent);
			sPSiteUpgradeThrottleSettings.Update(ensure: true);
			return sPSiteUpgradeThrottleSettings;
		}
		return null;
	}
}
