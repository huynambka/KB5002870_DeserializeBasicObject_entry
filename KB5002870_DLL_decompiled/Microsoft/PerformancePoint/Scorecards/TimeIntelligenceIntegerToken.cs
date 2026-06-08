using System;
using System.Xml.Serialization;

namespace Microsoft.PerformancePoint.Scorecards;

[Serializable]
public class TimeIntelligenceIntegerToken : TimeIntelligenceOperandToken
{
	private int _integerValue;

	[XmlIgnore]
	public override string DisplayName => ClientResources.GetString("TimeIntelligence_IntegerToken");

	public int IntegerValue
	{
		get
		{
			return _integerValue;
		}
		set
		{
			_integerValue = value;
		}
	}

	public TimeIntelligenceIntegerToken()
	{
		_integerValue = 0;
	}

	public TimeIntelligenceIntegerToken(int firstPosition, int lastPosition, string textValue)
		: base(firstPosition, lastPosition, textValue)
	{
		CheckValidity();
	}

	public TimeIntelligenceIntegerToken(TimeIntelligenceIntegerToken template)
		: base(template)
	{
		if (template == null)
		{
			throw new ArgumentException(ClientResources.GetString("Parameter_Null"), ClientResources.GetString("Template"));
		}
		CheckValidity();
		IntegerValue = template.IntegerValue;
	}

	public override object Clone()
	{
		return new TimeIntelligenceIntegerToken(this);
	}

	private void CheckValidity()
	{
		if (int.TryParse(base.TextValue, out var result))
		{
			_integerValue = result;
			base.IsValid = true;
		}
		else
		{
			_integerValue = 0;
			base.IsValid = false;
		}
	}
}
