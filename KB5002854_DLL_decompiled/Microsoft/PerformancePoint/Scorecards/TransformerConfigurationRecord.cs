using System;

namespace Microsoft.PerformancePoint.Scorecards;

[Serializable]
public class TransformerConfigurationRecord
{
	private ProviderConsumerTransformations _providerConsumerTransformations;

	private TransformConditionalVisibilityRecord _conditionalVisibilityRecord;

	public ProviderConsumerTransformations ProviderConsumerTransformations
	{
		get
		{
			if (_providerConsumerTransformations == null)
			{
				_providerConsumerTransformations = new ProviderConsumerTransformations();
			}
			return _providerConsumerTransformations;
		}
		set
		{
			_providerConsumerTransformations = value;
		}
	}

	public TransformConditionalVisibilityRecord ConditionalVisibilityRecord
	{
		get
		{
			if (_conditionalVisibilityRecord == null)
			{
				_conditionalVisibilityRecord = new TransformConditionalVisibilityRecord();
			}
			return _conditionalVisibilityRecord;
		}
		set
		{
			_conditionalVisibilityRecord = value;
		}
	}

	public TransformerConfigurationRecord()
	{
	}

	public TransformerConfigurationRecord(ProviderConsumerTransformations providerConsumerTransformations, TransformConditionalVisibilityRecord conditionalVisibilityRecord)
	{
		_providerConsumerTransformations = providerConsumerTransformations;
		_conditionalVisibilityRecord = conditionalVisibilityRecord;
	}

	public bool IsValid()
	{
		if (_providerConsumerTransformations == null || _conditionalVisibilityRecord == null || !_providerConsumerTransformations.IsValid() || !_conditionalVisibilityRecord.IsValid())
		{
			return false;
		}
		return true;
	}
}
