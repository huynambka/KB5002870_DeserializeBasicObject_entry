using System;
using System.Collections.Generic;
using System.Linq;

namespace Microsoft.Office.CompliancePolicy.PolicyEvaluation;

public sealed class AndCondition : Condition
{
	private List<Condition> subConditions = new List<Condition>(4);

	public override ConditionType ConditionType => ConditionType.And;

	public List<Condition> SubConditions => subConditions;

	public override Version MinimumVersion
	{
		get
		{
			Version version = base.MinimumVersion;
			foreach (Condition subCondition in SubConditions)
			{
				Version minimumVersion = subCondition.MinimumVersion;
				if (version < minimumVersion)
				{
					version = minimumVersion;
				}
			}
			return version;
		}
	}

	public override void Link(LinkingContext context)
	{
		foreach (Condition subCondition in subConditions)
		{
			subCondition.Link(context);
		}
	}

	public override bool Evaluate(PolicyEvaluationContext context)
	{
		return subConditions.All((Condition condition) => condition.Evaluate(context));
	}

	public override void GetSupplementalData(SupplementalData data)
	{
		foreach (Condition subCondition in SubConditions)
		{
			subCondition.GetSupplementalData(data);
		}
	}

	internal static AndCondition Create(ConditionData conditionData, CreationContext creationContext, Loader loader)
	{
		AndCondition andCondition = new AndCondition();
		foreach (ConditionData subConditionsDatum in conditionData.SubConditionsData)
		{
			andCondition.SubConditions.Add(loader.CreateCondition(subConditionsDatum, creationContext));
		}
		return andCondition;
	}
}
