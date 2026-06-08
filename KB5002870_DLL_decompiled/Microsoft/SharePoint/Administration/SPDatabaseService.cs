using System;
using System.Data.SqlClient;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration;

[Guid("90366CC7-06B5-4e15-A616-2FD806648522")]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class SPDatabaseService : SPWindowsService
{
	[Persisted]
	private int m_ConnectionTimeout = 60;

	[Persisted]
	private int m_CommandTimeout;

	[Persisted]
	private int m_maxPoolSize = 100;

	[Persisted]
	private int m_minPoolSize;

	[Persisted]
	private bool m_usePooling = true;

	[Persisted]
	private int m_packetSize = 8000;

	[Persisted]
	private bool m_bSqlTraceEnabled;

	[Persisted]
	private bool m_AllowDatabaseWithHigherSchemaVersion;

	[Persisted]
	private double m_QueryLoggingThreshold = 5000.0;

	public int ConnectionTimeout
	{
		get
		{
			return m_ConnectionTimeout;
		}
		set
		{
			m_ConnectionTimeout = value;
		}
	}

	public int CommandTimeout
	{
		get
		{
			return m_CommandTimeout;
		}
		set
		{
			m_CommandTimeout = value;
		}
	}

	internal bool SqlTraceEnabled
	{
		get
		{
			return m_bSqlTraceEnabled;
		}
		set
		{
			m_bSqlTraceEnabled = value;
		}
	}

	public int MaximumPoolSize
	{
		get
		{
			return m_maxPoolSize;
		}
		set
		{
			m_maxPoolSize = value;
		}
	}

	public int MinimumPoolSize
	{
		get
		{
			return m_minPoolSize;
		}
		set
		{
			m_minPoolSize = value;
		}
	}

	internal bool UsePooling
	{
		get
		{
			return m_usePooling;
		}
		set
		{
			m_usePooling = value;
		}
	}

	public int PacketSize
	{
		get
		{
			return m_packetSize;
		}
		set
		{
			if (value > 32768 || value < 512)
			{
				throw new ArgumentOutOfRangeException();
			}
			m_packetSize = value;
		}
	}

	public TimeSpan QueryLoggingThreshold
	{
		get
		{
			return TimeSpan.FromMilliseconds(m_QueryLoggingThreshold);
		}
		set
		{
			m_QueryLoggingThreshold = value.TotalMilliseconds;
		}
	}

	public bool AllowDatabaseWithHigherSchemaVersion
	{
		get
		{
			return m_AllowDatabaseWithHigherSchemaVersion;
		}
		set
		{
			m_AllowDatabaseWithHigherSchemaVersion = value;
		}
	}

	internal override bool IsMonitorable => false;

	public override bool SystemService => true;

	internal static SPDatabaseService Local => SPFarm.LocalOrThrow.Services.GetValue<SPDatabaseService>();

	public override string TypeName => SPResource.GetString("DatabaseServiceInstanceTypeName");

	public override string Description => SPResource.GetString("DatabaseServiceDescription");

	public SPDatabaseService()
	{
	}

	public SPDatabaseService(string name, SPFarm farm)
		: base(name, farm)
	{
		base.ProcessIdentity.IsCredentialUpdateEnabled = false;
		base.ProcessIdentity.IsCredentialDeploymentEnabled = false;
	}

	public override void Update()
	{
		UpdateRegistryDsn();
		base.Update();
		SqlQueryData.MonitorableDuration = m_QueryLoggingThreshold;
	}

	protected override void OnPreCreate()
	{
	}

	protected override void OnDeserialization()
	{
		base.OnDeserialization();
		UpdateRegistryDsn();
		SqlQueryData.MonitorableDuration = m_QueryLoggingThreshold;
	}

	private void UpdateRegistryDsn()
	{
		try
		{
			string registryConnectionString = SPConfigurationDatabase.RegistryConnectionString;
			if (!string.IsNullOrEmpty(registryConnectionString))
			{
				SqlConnectionStringBuilder sqlConnectionStringBuilder = new SqlConnectionStringBuilder(registryConnectionString);
				if (sqlConnectionStringBuilder.ConnectTimeout != ConnectionTimeout)
				{
					sqlConnectionStringBuilder.ConnectTimeout = ConnectionTimeout;
					SPConfigurationDatabase.RegistryConnectionString = sqlConnectionStringBuilder.ToString();
				}
			}
		}
		catch
		{
		}
	}
}
