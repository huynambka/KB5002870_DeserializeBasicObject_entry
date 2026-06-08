using System;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.Office.Project.Server.Administration;

[Serializable]
public sealed class QueueStatsUsageEntry : SPUsageEntry, ISerializableUsageEntry
{
	private Guid _siteCollectionId;

	private int _jobTypeId;

	private Guid _jobId;

	private DateTime _creationDate;

	private long _waitTime;

	private long _processingTime;

	private long _totalTime;

	private int _completionState;

	private Guid _queueCorrelationId;

	public override Type ParentType => typeof(QueueStatsUsageDefinition);

	public Guid SiteCollectionId
	{
		get
		{
			return _siteCollectionId;
		}
		set
		{
			_siteCollectionId = value;
		}
	}

	public int JobTypeId
	{
		get
		{
			return _jobTypeId;
		}
		set
		{
			_jobTypeId = value;
		}
	}

	public Guid JobId
	{
		get
		{
			return _jobId;
		}
		set
		{
			_jobId = value;
		}
	}

	public DateTime CreationDate
	{
		get
		{
			return _creationDate;
		}
		set
		{
			_creationDate = value;
		}
	}

	public long WaitTime
	{
		get
		{
			return _waitTime;
		}
		set
		{
			_waitTime = value;
		}
	}

	public long ProcessingTime
	{
		get
		{
			return _processingTime;
		}
		set
		{
			_processingTime = value;
		}
	}

	public long TotalTime
	{
		get
		{
			return _totalTime;
		}
		set
		{
			_totalTime = value;
		}
	}

	public int CompletionState
	{
		get
		{
			return _completionState;
		}
		set
		{
			_completionState = value;
		}
	}

	public Guid QueueCorrelationId
	{
		get
		{
			return _queueCorrelationId;
		}
		set
		{
			_queueCorrelationId = value;
		}
	}

	public QueueStatsUsageEntry()
	{
	}

	public QueueStatsUsageEntry(SPKeyValuePairSerializationInfo info)
		: base(info)
	{
		info.TryGetValue<Guid>(QueueStatsUsageDefinition.SiteCollectionIdColName(), ref _siteCollectionId);
		info.TryGetValue<int>(QueueStatsUsageDefinition.JobTypeIdColName(), ref _jobTypeId);
		info.TryGetValue<Guid>(QueueStatsUsageDefinition.JobIdColName(), ref _jobId);
		info.TryGetValue<DateTime>(QueueStatsUsageDefinition.CreationDateColName(), ref _creationDate);
		info.TryGetValue<long>(QueueStatsUsageDefinition.WaitTimeColName(), ref _waitTime);
		info.TryGetValue<long>(QueueStatsUsageDefinition.ProcessingTimeColName(), ref _processingTime);
		info.TryGetValue<long>(QueueStatsUsageDefinition.TotalTimeColName(), ref _totalTime);
		info.TryGetValue<int>(QueueStatsUsageDefinition.CompletionStateColName(), ref _completionState);
		info.TryGetValue<Guid>(QueueStatsUsageDefinition.QueueCorrelationIdColName(), ref _queueCorrelationId);
	}

	public QueueStatsUsageEntry(object[] value)
		: base(value)
	{
		_siteCollectionId = (Guid)value[SPUsageEntry.CommonColumnCount];
		_jobTypeId = (int)value[SPUsageEntry.CommonColumnCount + 1];
		_jobId = (Guid)value[SPUsageEntry.CommonColumnCount + 2];
		_creationDate = (DateTime)value[SPUsageEntry.CommonColumnCount + 3];
		_waitTime = (long)value[SPUsageEntry.CommonColumnCount + 4];
		_processingTime = (long)value[SPUsageEntry.CommonColumnCount + 5];
		_totalTime = (long)value[SPUsageEntry.CommonColumnCount + 6];
		_completionState = (int)value[SPUsageEntry.CommonColumnCount + 7];
		if (value.Length > SPUsageEntry.CommonColumnCount + 8)
		{
			_queueCorrelationId = (Guid)value[SPUsageEntry.CommonColumnCount + 8];
		}
	}

	void ISerializableUsageEntry.GetObjectData(SPKeyValuePairSerializationInfo info)
	{
		info.AddValue(QueueStatsUsageDefinition.SiteCollectionIdColName(), (object)_siteCollectionId);
		info.AddValue(QueueStatsUsageDefinition.JobTypeIdColName(), (object)_jobTypeId);
		info.AddValue(QueueStatsUsageDefinition.JobIdColName(), (object)_jobId);
		info.AddValue(QueueStatsUsageDefinition.CreationDateColName(), (object)_creationDate);
		info.AddValue(QueueStatsUsageDefinition.WaitTimeColName(), (object)_waitTime);
		info.AddValue(QueueStatsUsageDefinition.ProcessingTimeColName(), (object)_processingTime);
		info.AddValue(QueueStatsUsageDefinition.TotalTimeColName(), (object)_totalTime);
		info.AddValue(QueueStatsUsageDefinition.CompletionStateColName(), (object)_completionState);
		info.AddValue(QueueStatsUsageDefinition.QueueCorrelationIdColName(), (object)_queueCorrelationId);
	}
}
