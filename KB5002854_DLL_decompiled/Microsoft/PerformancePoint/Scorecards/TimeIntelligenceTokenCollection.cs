using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Runtime.Serialization;
using System.Xml.Serialization;

namespace Microsoft.PerformancePoint.Scorecards;

[KnownType(typeof(TimeIntelligenceCloseParenthesesToken))]
[KnownType(typeof(TimeIntelligenceCommaOperatorToken))]
[KnownType(typeof(TimeIntelligenceFunctionOperatorToken))]
[KnownType(typeof(TimeIntelligenceFunctionToken))]
[KnownType(typeof(TimeIntelligenceIdentifierToken))]
[KnownType(typeof(TimeIntelligenceIntegerToken))]
[KnownType(typeof(TimeIntelligenceLagOperatorToken))]
[KnownType(typeof(TimeIntelligenceLeadOperatorToken))]
[KnownType(typeof(TimeIntelligenceMemberToken))]
[KnownType(typeof(TimeIntelligenceOpenParenthesesToken))]
[KnownType(typeof(TimeIntelligenceOperandToken))]
[KnownType(typeof(TimeIntelligenceOperatorToken))]
[KnownType(typeof(TimeIntelligenceParenthesesToken))]
[KnownType(typeof(TimeIntelligenceRangeOperatorToken))]
[KnownType(typeof(TimeIntelligenceToken))]
[Serializable]
[XmlInclude(typeof(TimeIntelligenceCloseParenthesesToken))]
[XmlInclude(typeof(TimeIntelligenceCommaOperatorToken))]
[XmlInclude(typeof(TimeIntelligenceFunctionOperatorToken))]
[XmlInclude(typeof(TimeIntelligenceFunctionToken))]
[XmlInclude(typeof(TimeIntelligenceIdentifierToken))]
[XmlInclude(typeof(TimeIntelligenceIntegerToken))]
[XmlInclude(typeof(TimeIntelligenceLagOperatorToken))]
[XmlInclude(typeof(TimeIntelligenceLeadOperatorToken))]
[XmlInclude(typeof(TimeIntelligenceMemberToken))]
[XmlInclude(typeof(TimeIntelligenceOpenParenthesesToken))]
[XmlInclude(typeof(TimeIntelligenceOperandToken))]
[XmlInclude(typeof(TimeIntelligenceOperatorToken))]
[XmlInclude(typeof(TimeIntelligenceParenthesesToken))]
[XmlInclude(typeof(TimeIntelligenceRangeOperatorToken))]
[XmlInclude(typeof(TimeIntelligenceToken))]
public class TimeIntelligenceTokenCollection : Collection<TimeIntelligenceToken>
{
	public void AddRange(IEnumerable<TimeIntelligenceToken> collection)
	{
		foreach (TimeIntelligenceToken item in collection)
		{
			Add(item);
		}
	}
}
