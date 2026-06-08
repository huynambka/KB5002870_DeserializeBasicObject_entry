using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;

namespace Microsoft.Office.Project.Server.Base;

public class EngagementUpdateTracker : IUpdateTracker
{
	private Dictionary<string, PropertyUpdate> _updatesByPropName = new Dictionary<string, PropertyUpdate>();

	private List<EngagementTimephasedUpdate> _timephasedUpdates = new List<EngagementTimephasedUpdate>();

	private static string[] _fieldUpdateOrder = new string[9] { "RES_UID", "DRAFT_START_DATE", "COMMITTED_START_DATE", "DRAFT_FINISH_DATE", "COMMITTED_FINISH_DATE", "DRAFT_MAX_UNITS", "COMMITTED_MAX_UNITS", "DRAFT_WORK", "COMMITTED_WORK" };

	public IEnumerable<TrackedUpdate> Updates
	{
		get
		{
			List<TrackedUpdate> list = new List<TrackedUpdate>();
			string[] fieldUpdateOrder = _fieldUpdateOrder;
			foreach (string key in fieldUpdateOrder)
			{
				if (_updatesByPropName.TryGetValue(key, out var value))
				{
					list.Add(value);
				}
			}
			list.AddRange(_timephasedUpdates);
			return list;
		}
	}

	public bool HasUpdates
	{
		get
		{
			if (!_updatesByPropName.Any())
			{
				return _timephasedUpdates.Any();
			}
			return true;
		}
	}

	public void AddUpdate(TrackedUpdate update)
	{
		PropertyUpdate propertyUpdate = update as PropertyUpdate;
		if (propertyUpdate != null)
		{
			_updatesByPropName[propertyUpdate.PropertyName] = propertyUpdate;
			return;
		}
		EngagementTimephasedUpdate item;
		if ((item = update as EngagementTimephasedUpdate) != null)
		{
			_timephasedUpdates.Add(item);
			return;
		}
		string message = string.Format(CultureInfo.InvariantCulture, "{0} is not a supported TrackedUpdate type for engagements.", new object[1] { update.GetType().Name });
		throw new InvalidOperationException(message);
	}

	public void ResetUpdateTracking()
	{
		_updatesByPropName.Clear();
		_timephasedUpdates.Clear();
	}
}
