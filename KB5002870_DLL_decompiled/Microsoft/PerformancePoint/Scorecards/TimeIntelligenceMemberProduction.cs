using System;

namespace Microsoft.PerformancePoint.Scorecards;

[Serializable]
public class TimeIntelligenceMemberProduction : TimeIntelligenceProduction
{
	private DateAggregationTypes _level;

	private DateAggregationTypes _captionLevel;

	private int _formulaOffset;

	private bool _produceCalculatedMember;

	private string _expression;

	private string _captionExpression;

	private string _tag;

	private string _memberUniqueName;

	private TimeIntelligenceCalculatedMemberConstructType _calculatedMemberConstructType;

	public DateAggregationTypes Level
	{
		get
		{
			return _level;
		}
		set
		{
			_level = value;
		}
	}

	public DateAggregationTypes CaptionLevel
	{
		get
		{
			return _captionLevel;
		}
		set
		{
			_captionLevel = value;
		}
	}

	public string MemberUniqueName
	{
		get
		{
			return _memberUniqueName;
		}
		set
		{
			_memberUniqueName = value;
		}
	}

	public int FormulaOffset
	{
		get
		{
			return _formulaOffset;
		}
		set
		{
			_formulaOffset = value;
		}
	}

	public bool ProduceCalculatedMember
	{
		get
		{
			return _produceCalculatedMember;
		}
		set
		{
			_produceCalculatedMember = value;
		}
	}

	public string Expression
	{
		get
		{
			return _expression;
		}
		set
		{
			_expression = value;
		}
	}

	public string CaptionExpression
	{
		get
		{
			return _captionExpression;
		}
		set
		{
			_captionExpression = value;
		}
	}

	public TimeIntelligenceCalculatedMemberConstructType CalculatedMemberConstructType
	{
		get
		{
			return _calculatedMemberConstructType;
		}
		set
		{
			_calculatedMemberConstructType = value;
		}
	}

	public string Tag
	{
		get
		{
			return _tag;
		}
		set
		{
			_tag = value;
		}
	}

	public override void CopyFrom(TimeIntelligenceProduction element)
	{
		base.CopyFrom(element);
		if (element is TimeIntelligenceMemberProduction timeIntelligenceMemberProduction)
		{
			_level = timeIntelligenceMemberProduction.Level;
			_captionLevel = timeIntelligenceMemberProduction.CaptionLevel;
			_formulaOffset = timeIntelligenceMemberProduction.FormulaOffset;
			_produceCalculatedMember = timeIntelligenceMemberProduction.ProduceCalculatedMember;
			_expression = timeIntelligenceMemberProduction.Expression;
			_captionExpression = timeIntelligenceMemberProduction.CaptionExpression;
			_memberUniqueName = timeIntelligenceMemberProduction.MemberUniqueName;
			_calculatedMemberConstructType = timeIntelligenceMemberProduction.CalculatedMemberConstructType;
			_tag = timeIntelligenceMemberProduction.Tag;
		}
	}
}
