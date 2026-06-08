using System;
using System.Xml.Serialization;

namespace Microsoft.PerformancePoint.Scorecards;

[Serializable]
public class TimeIntelligenceMemberToken : TimeIntelligenceOperandToken
{
	private DateAggregationTypes _enumValue;

	[XmlIgnore]
	public override string DisplayName => ClientResources.GetString("TimeIntelligence_MemberToken");

	public DateAggregationTypes AggregationLevel
	{
		get
		{
			return _enumValue;
		}
		set
		{
			_enumValue = value;
		}
	}

	public TimeIntelligenceMemberToken()
	{
		_enumValue = DateAggregationTypes.None;
	}

	public TimeIntelligenceMemberToken(int firstPosition, int lastPosition, string textValue)
		: base(firstPosition, lastPosition, textValue)
	{
		CheckValidity();
	}

	public TimeIntelligenceMemberToken(TimeIntelligenceMemberToken template)
		: base(template)
	{
		CheckValidity();
	}

	public override object Clone()
	{
		return new TimeIntelligenceMemberToken(this);
	}

	private void CheckValidity()
	{
		base.IsValid = false;
		try
		{
			_enumValue = (DateAggregationTypes)Enum.Parse(typeof(DateAggregationTypes), base.TextValue, ignoreCase: true);
			base.IsValid = true;
		}
		catch (Exception)
		{
			_enumValue = DateAggregationTypes.None;
			base.IsValid = false;
		}
	}
}
