using System.Runtime.InteropServices;
using System.Security.Permissions;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Administration.Claims;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.IdentityModel;

[Guid("2F460FD4-DAB4-42CE-9ABC-748256874205")]
[PermissionSet(SecurityAction.Assert, Name = "FullTrust")]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
internal sealed class SPMonitoredScopeThreshold : SPPersistedObject
{
	private const string DefaultObjectName = "MonitoredScopeThreshold";

	[Persisted]
	private uint m_ServerToServerIncomingThreshold = 100u;

	[Persisted]
	private uint m_MarketplaceIncomingThreshold = 100u;

	[Persisted]
	private uint m_LoopbackIncomingThreshold = 100u;

	[Persisted]
	private uint m_MarketplaceOutgoingThreshold = 100u;

	[Persisted]
	private uint m_MarketplaceOutgoingAllOverheadThreshold = 100u;

	private static SPMonitoredScopeThreshold s_Local;

	internal static SPMonitoredScopeThreshold Local
	{
		get
		{
			if (null == s_Local)
			{
				SPSecurityTokenServiceManager localOrThrow = SPSecurityTokenServiceManager.LocalOrThrow;
				s_Local = localOrThrow.MonitoredScopeThresholds;
			}
			return s_Local;
		}
	}

	public uint ServerToServerIncomingThreshold
	{
		get
		{
			return m_ServerToServerIncomingThreshold;
		}
		set
		{
			m_ServerToServerIncomingThreshold = value;
		}
	}

	public uint MarketplaceIncomingThreshold
	{
		get
		{
			return m_MarketplaceIncomingThreshold;
		}
		set
		{
			m_MarketplaceIncomingThreshold = value;
		}
	}

	public uint LoopbackIncomingThreshold
	{
		get
		{
			return m_LoopbackIncomingThreshold;
		}
		set
		{
			m_LoopbackIncomingThreshold = value;
		}
	}

	public uint MarketplaceOutgoingThreshold
	{
		get
		{
			return m_MarketplaceOutgoingThreshold;
		}
		set
		{
			m_MarketplaceOutgoingThreshold = value;
		}
	}

	public uint MarketplaceOutgoingAllOverheadThreshold
	{
		get
		{
			return m_MarketplaceOutgoingAllOverheadThreshold;
		}
		set
		{
			m_MarketplaceOutgoingAllOverheadThreshold = value;
		}
	}

	internal SPMonitoredScopeThreshold()
	{
	}

	internal SPMonitoredScopeThreshold(SPPersistedObject parent)
		: base("MonitoredScopeThreshold", parent)
	{
	}
}
