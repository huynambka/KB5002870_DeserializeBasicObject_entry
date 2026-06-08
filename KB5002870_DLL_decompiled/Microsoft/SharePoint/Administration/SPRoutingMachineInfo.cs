using System;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration;

[Guid("5D2E99EB-B6E3-476A-B384-B79BCEF67349")]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public abstract class SPRoutingMachineInfo : SPPersistedObject
{
	[Persisted]
	private SPRoutingMachineAvailability m_Availability;

	[Persisted]
	private bool m_DisableConnectionGrouping;

	[Persisted]
	private SPRoutingOutgoingScheme m_OutgoingScheme;

	[Persisted]
	private int m_OutgoingPort = -1;

	[Persisted]
	private string m_OutgoingHost;

	[Persisted]
	private double m_StaticWeighting = 1.0;

	[Persisted]
	private TimeSpan m_PingTimeout = TimeSpan.FromSeconds(1.0);

	[Persisted]
	private bool m_PingEnabled = true;

	public SPRoutingMachineAvailability Availability
	{
		get
		{
			return m_Availability;
		}
		set
		{
			m_Availability = value;
		}
	}

	internal bool DisableConnectionGrouping
	{
		get
		{
			return m_DisableConnectionGrouping;
		}
		set
		{
			m_DisableConnectionGrouping = value;
		}
	}

	public double StaticWeighting
	{
		get
		{
			return m_StaticWeighting;
		}
		set
		{
			m_StaticWeighting = value;
		}
	}

	public SPRoutingOutgoingScheme OutgoingScheme
	{
		get
		{
			return m_OutgoingScheme;
		}
		set
		{
			m_OutgoingScheme = value;
		}
	}

	public int? OutgoingPort
	{
		get
		{
			int? result = null;
			if (m_OutgoingPort > 0)
			{
				result = m_OutgoingPort;
			}
			return result;
		}
		set
		{
			int outgoingPort = -1;
			if (value.HasValue)
			{
				outgoingPort = value.Value;
			}
			m_OutgoingPort = outgoingPort;
		}
	}

	public string OutgoingHost
	{
		get
		{
			return m_OutgoingHost;
		}
		set
		{
			m_OutgoingHost = value;
		}
	}

	public TimeSpan PingTimeout
	{
		get
		{
			return m_PingTimeout;
		}
		set
		{
			if (value <= TimeSpan.Zero)
			{
				throw new ArgumentOutOfRangeException("value");
			}
			m_PingTimeout = value;
		}
	}

	public bool PingEnabled
	{
		get
		{
			return m_PingEnabled;
		}
		set
		{
			m_PingEnabled = value;
		}
	}

	protected SPRoutingMachineInfo()
	{
	}

	protected SPRoutingMachineInfo(string name, SPRequestManagementSettings parent, Guid id)
		: base(GetMachineAddress(name), parent, id)
	{
	}

	internal static string GetMachineAddress(string input)
	{
		return input.ToUpperInvariant();
	}
}
