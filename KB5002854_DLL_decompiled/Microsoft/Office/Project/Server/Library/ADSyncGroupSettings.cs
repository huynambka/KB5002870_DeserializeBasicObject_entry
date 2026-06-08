using System;

namespace Microsoft.Office.Project.Server.Library;

[CLSCompliant(true)]
[Serializable]
public class ADSyncGroupSettings
{
	private bool _scheduledUpdates;

	private ADSyncStatus _lastStatus;

	private DateTime _lastUpdateTime;

	private int _updateFrequency;

	private DateTime _startUpdateDateTime;

	private bool _autoReactivateInactiveUsers;

	private string _onlineUserAccountPopertyName;

	[NonSerialized]
	private string _onlineTenantDistinguishedName;

	public bool ScheduledUpdates
	{
		get
		{
			return _scheduledUpdates;
		}
		set
		{
			_scheduledUpdates = value;
		}
	}

	public ADSyncStatus Status
	{
		get
		{
			return _lastStatus;
		}
		set
		{
			_lastStatus = value;
		}
	}

	public DateTime LastUpdateTime
	{
		get
		{
			return _lastUpdateTime;
		}
		set
		{
			_lastUpdateTime = value;
		}
	}

	[PSObsolete]
	public int UpdateFrequency
	{
		get
		{
			return _updateFrequency;
		}
		set
		{
			_updateFrequency = value;
		}
	}

	[PSObsolete]
	public ADSyncFrequencyUnit UpdateFrequencyUnit { get; set; }

	[PSObsolete]
	public DateTime StartUpdateTime
	{
		get
		{
			return _startUpdateDateTime;
		}
		set
		{
			_startUpdateDateTime = value;
		}
	}

	public bool AutoReactivateInactiveUsers
	{
		get
		{
			return _autoReactivateInactiveUsers;
		}
		set
		{
			_autoReactivateInactiveUsers = value;
		}
	}

	public string OnlineUserAccountPopertyName
	{
		get
		{
			return _onlineUserAccountPopertyName;
		}
		set
		{
			_onlineUserAccountPopertyName = value;
		}
	}

	internal string OnlineTenantDistinguishedName
	{
		get
		{
			return _onlineTenantDistinguishedName;
		}
		set
		{
			_onlineTenantDistinguishedName = value;
		}
	}
}
