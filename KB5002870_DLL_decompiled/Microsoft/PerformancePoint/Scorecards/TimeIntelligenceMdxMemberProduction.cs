using System;

namespace Microsoft.PerformancePoint.Scorecards;

[Serializable]
public class TimeIntelligenceMdxMemberProduction : TimeIntelligenceMemberProduction
{
	private TimeIntelligenceLevelBinding _levelBinding;

	private int _referenceOffset;

	public TimeIntelligenceLevelBinding LevelBinding
	{
		get
		{
			return _levelBinding;
		}
		set
		{
			_levelBinding = value;
		}
	}

	public int ReferenceOffset
	{
		get
		{
			return _referenceOffset;
		}
		set
		{
			_referenceOffset = value;
		}
	}

	public int TotalOffset => base.FormulaOffset + _referenceOffset;

	public virtual void CopyFrom(TimeIntelligenceMemberProduction element)
	{
		CopyFrom((TimeIntelligenceProduction)element);
		if (element is TimeIntelligenceMdxMemberProduction timeIntelligenceMdxMemberProduction)
		{
			_levelBinding = new TimeIntelligenceLevelBinding();
			_levelBinding.CopyFrom(timeIntelligenceMdxMemberProduction.LevelBinding);
			_referenceOffset = timeIntelligenceMdxMemberProduction.ReferenceOffset;
		}
	}
}
