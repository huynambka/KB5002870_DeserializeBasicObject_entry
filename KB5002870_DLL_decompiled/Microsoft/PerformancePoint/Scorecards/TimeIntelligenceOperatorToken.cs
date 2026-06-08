using System;
using System.Collections.Generic;
using System.Xml.Serialization;

namespace Microsoft.PerformancePoint.Scorecards;

[Serializable]
public class TimeIntelligenceOperatorToken : TimeIntelligenceToken
{
	private static readonly List<Type> _precedance = new List<Type>(new Type[4]
	{
		typeof(TimeIntelligenceFunctionOperatorToken),
		typeof(TimeIntelligenceOffsetOperatorToken),
		typeof(TimeIntelligenceRangeOperatorToken),
		typeof(TimeIntelligenceCommaOperatorToken)
	});

	[XmlIgnore]
	public override string DisplayName => ClientResources.GetString("TimeIntelligence_OperatorToken");

	public TimeIntelligenceOperatorToken()
	{
	}

	public TimeIntelligenceOperatorToken(int position, char charValue)
		: base(position, charValue)
	{
	}

	public TimeIntelligenceOperatorToken(TimeIntelligenceOperatorToken template)
		: base(template)
	{
	}

	public override object Clone()
	{
		return new TimeIntelligenceOperatorToken(this);
	}

	public static int Compare(TimeIntelligenceOperatorToken lhs, TimeIntelligenceOperatorToken rhs)
	{
		int num = -1;
		int num2 = -1;
		for (int i = 0; i < _precedance.Count; i++)
		{
			if (TimeIntelligenceToken.IsA(lhs, _precedance[i]))
			{
				num = i;
			}
			if (TimeIntelligenceToken.IsA(rhs, _precedance[i]))
			{
				num2 = i;
			}
		}
		if (num < num2)
		{
			return 1;
		}
		if (num > num2)
		{
			return -1;
		}
		return 0;
	}
}
