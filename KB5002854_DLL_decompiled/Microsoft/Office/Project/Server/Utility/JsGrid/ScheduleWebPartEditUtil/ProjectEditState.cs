using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.Office.Project.Server.Library;

namespace Microsoft.Office.Project.Server.Utility.JsGrid.ScheduleWebPartEditUtil;

internal class ProjectEditState
{
	private class SequenceUpdate
	{
		private IDictionary<Guid, TaskUpdate> _taskUpdates;

		private IDictionary<Guid, AssignmentUpdate> _assnUpdates;

		public IDictionary<Guid, TaskUpdate> TaskUpdates
		{
			get
			{
				if (_taskUpdates == null)
				{
					_taskUpdates = new Dictionary<Guid, TaskUpdate>();
				}
				return _taskUpdates;
			}
		}

		public IDictionary<Guid, AssignmentUpdate> AssignmentUpdates
		{
			get
			{
				if (_assnUpdates == null)
				{
					_assnUpdates = new Dictionary<Guid, AssignmentUpdate>();
				}
				return _assnUpdates;
			}
		}

		private SequenceUpdate()
		{
		}
	}

	private class TaskUpdate
	{
		public IEnumerable<Guid> Assns { get; set; }

		private TaskUpdate()
		{
		}
	}

	private class AssignmentUpdate
	{
		private IDictionary<string, object> _updates;

		public IDictionary<string, object> Updates
		{
			get
			{
				if (_updates == null)
				{
					_updates = new Dictionary<string, object>();
				}
				return _updates;
			}
		}

		private AssignmentUpdate()
		{
		}
	}

	private IDictionary<int, SequenceUpdate> _seqUpdates = new Dictionary<int, SequenceUpdate>();

	public IEnumerable<Guid> GetAssignmentForChangeAndTask(int seqNumber, Guid taskUid)
	{
		if (!_seqUpdates.ContainsKey(seqNumber) || !_seqUpdates[seqNumber].TaskUpdates.ContainsKey(taskUid))
		{
			return null;
		}
		return _seqUpdates[seqNumber].TaskUpdates[taskUid].Assns;
	}

	public SortedDictionary<int, IDictionary<Guid, IDictionary<string, object>>> GetAllMappedAssnUpdates()
	{
		SortedDictionary<int, IDictionary<Guid, IDictionary<string, object>>> sortedDictionary = new SortedDictionary<int, IDictionary<Guid, IDictionary<string, object>>>();
		sortedDictionary.AppendDictionary(((IEnumerable<KeyValuePair<int, SequenceUpdate>>)_seqUpdates).ToDictionary((Func<KeyValuePair<int, SequenceUpdate>, int>)((KeyValuePair<int, SequenceUpdate> kvp) => kvp.Key), (Func<KeyValuePair<int, SequenceUpdate>, IDictionary<Guid, IDictionary<string, object>>>)((KeyValuePair<int, SequenceUpdate> kvp) => kvp.Value.AssignmentUpdates.ToDictionary((KeyValuePair<Guid, AssignmentUpdate> assnKvp) => assnKvp.Key, (KeyValuePair<Guid, AssignmentUpdate> assnKvp) => assnKvp.Value.Updates))));
		return sortedDictionary;
	}
}
