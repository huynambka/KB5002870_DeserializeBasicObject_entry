using System;
using System.Collections.Generic;

namespace Microsoft.PerformancePoint.Scorecards;

[Serializable]
public class ProviderConsumerTransformations
{
	private List<TransformProviderConsumerRecord> _records;

	public List<TransformProviderConsumerRecord> Records
	{
		get
		{
			if (_records == null)
			{
				_records = new List<TransformProviderConsumerRecord>();
			}
			return _records;
		}
		set
		{
			_records = value;
		}
	}

	public ProviderConsumerTransformations()
	{
	}

	public ProviderConsumerTransformations(List<TransformProviderConsumerRecord> list)
	{
		_records = new List<TransformProviderConsumerRecord>(list);
	}

	public TransformProviderConsumerRecord FindByMappingId(string mappingId)
	{
		return Records.Find((TransformProviderConsumerRecord record) => record.MappingId == mappingId);
	}

	public bool IsValid()
	{
		foreach (TransformProviderConsumerRecord record in Records)
		{
			if (!record.IsValid())
			{
				return false;
			}
		}
		return true;
	}
}
