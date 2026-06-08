using System.Collections.Generic;

namespace Microsoft.Office.CompliancePolicy.PolicyEvaluation;

public class AuditOperationsPredicate : PredicateCondition
{
	public override string Name => "auditOperations";

	public override ConditionType ConditionType => ConditionType.Predicate;

	public AuditOperationsPredicate(List<string> operations)
		: this(new Property("NotUsed", typeof(string)), operations)
	{
	}

	internal AuditOperationsPredicate(ConditionData conditionData, CreationContext creationContext, Loader loader)
		: this(conditionData.TextEntries)
	{
	}

	internal AuditOperationsPredicate(Property property, List<string> operations)
		: base(property, operations)
	{
	}

	public override bool OnEvaluate(PolicyEvaluationContext context)
	{
		return false;
	}

	internal static AuditOperationsPredicate Create(ConditionData conditionData, CreationContext creationContext, Loader loader)
	{
		return new AuditOperationsPredicate(conditionData, creationContext, loader);
	}
}
