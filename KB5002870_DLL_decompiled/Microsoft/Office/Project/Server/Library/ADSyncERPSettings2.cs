using System;
using System.Linq;

namespace Microsoft.Office.Project.Server.Library;

[CLSCompliant(true)]
[Obsolete("Use ADSyncERPSettings3 instead")]
[Serializable]
public class ADSyncERPSettings2
{
	private Guid[] _groupGuids;

	private bool _scheduledUpdates;

	private ADSyncStatus _lastStatus;

	private DateTime _lastUpdateTime;

	public Guid[] ADGroupGuids
	{
		get
		{
			if (_groupGuids != null)
			{
				return _groupGuids.Where((Guid g) => g != Guid.Empty).ToArray();
			}
			return new Guid[0];
		}
		set
		{
			_groupGuids = value;
		}
	}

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
}
