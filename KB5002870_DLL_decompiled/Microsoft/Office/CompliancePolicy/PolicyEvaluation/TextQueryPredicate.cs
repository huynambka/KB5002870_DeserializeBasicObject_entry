using System.Collections.Generic;

namespace Microsoft.Office.CompliancePolicy.PolicyEvaluation;

public class TextQueryPredicate : PredicateCondition
{
	private int maxSize = 16384;

	private string textQuery;

	public override string Name => "textQueryMatch";

	public override ConditionType ConditionType => ConditionType.Predicate;

	public string TextQuery
	{
		get
		{
			return textQuery;
		}
		set
		{
			if (value.Length > MaxSize)
			{
				throw new CompliancePolicyValidationException("Text query length of {0} exceeds maximum allowed length {1}", value.Length, MaxSize);
			}
			textQuery = value;
		}
	}

	public int MaxSize
	{
		get
		{
			return maxSize;
		}
		set
		{
			maxSize = value;
		}
	}

	public TextQueryPredicate(string textQuery)
		: this(new Property("QueryProperty", typeof(string)), new List<string>(1) { textQuery })
	{
		TextQuery = textQuery;
	}

	internal TextQueryPredicate(Property property, List<string> entries)
		: base(property, entries)
	{
		TextQuery = string.Join(" OR ", entries);
	}

	public override bool OnEvaluate(PolicyEvaluationContext context)
	{
		return true;
	}

	internal static TextQueryPredicate Create(ConditionData conditionData, CreationContext creationContext, Loader loader)
	{
		return new TextQueryPredicate(Property.CreateProperty(conditionData, creationContext), conditionData.TextEntries);
	}
}
