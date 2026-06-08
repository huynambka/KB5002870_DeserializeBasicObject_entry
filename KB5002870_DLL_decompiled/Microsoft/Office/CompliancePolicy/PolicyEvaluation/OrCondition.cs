using System;
using System.Collections.Generic;

namespace Microsoft.Office.CompliancePolicy.PolicyEvaluation;

public sealed class OrCondition : Condition
{
	private List<Condition> subConditions = new List<Condition>(4);

	public override ConditionType ConditionType => ConditionType.Or;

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
		bool result = false;
		foreach (Condition subCondition in subConditions)
		{
			if (subCondition.Evaluate(context))
			{
				result = true;
				if (base.EvaluationMode == ConditionEvaluationMode.Optimized)
				{
					return true;
				}
			}
		}
		return result;
	}

	public override void GetSupplementalData(SupplementalData data)
	{
		foreach (Condition subCondition in SubConditions)
		{
			subCondition.GetSupplementalData(data);
		}
	}

	internal static OrCondition Create(ConditionData conditionData, CreationContext creationContext, Loader loader)
	{
		OrCondition orCondition = new OrCondition();
		foreach (ConditionData subConditionsDatum in conditionData.SubConditionsData)
		{
			orCondition.SubConditions.Add(loader.CreateCondition(subConditionsDatum, creationContext));
		}
		return orCondition;
	}
}
