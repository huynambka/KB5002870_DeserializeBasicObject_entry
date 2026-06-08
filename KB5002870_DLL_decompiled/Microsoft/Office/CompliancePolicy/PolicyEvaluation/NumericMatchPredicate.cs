using System.Collections.Generic;

namespace Microsoft.Office.CompliancePolicy.PolicyEvaluation;

public sealed class NumericMatchPredicate : PredicateConditionCommon
{
	private delegate bool Operation(long lhs, long rhs);

	internal enum NumericOperationType : byte
	{
		Equals,
		NotEquals,
		LessThan,
		LessThanEquals,
		GreaterThan,
		GreaterThanEquals,
		BitAndEquals
	}

	private const string RhsTargetPropertyName = "rhsTarget";

	private const string LhsValuePropertyName = "lhsValue";

	private const string LhsTargetPropertyName = "lhsTarget";

	private const string OperationPropertyName = "operation";

	private static Dictionary<NumericOperationType, Operation> operationTable = new Dictionary<NumericOperationType, Operation>
	{
		{
			NumericOperationType.Equals,
			(long lhs, long rhs) => lhs == rhs
		},
		{
			NumericOperationType.NotEquals,
			(long lhs, long rhs) => lhs != rhs
		},
		{
			NumericOperationType.LessThan,
			(long lhs, long rhs) => lhs < rhs
		},
		{
			NumericOperationType.LessThanEquals,
			(long lhs, long rhs) => lhs <= rhs
		},
		{
			NumericOperationType.GreaterThan,
			(long lhs, long rhs) => lhs > rhs
		},
		{
			NumericOperationType.GreaterThanEquals,
			(long lhs, long rhs) => lhs >= rhs
		},
		{
			NumericOperationType.BitAndEquals,
			(long lhs, long rhs) => (lhs & rhs) == lhs
		}
	};

	private NumericOperationType operationType;

	private long lhsValue;

	private NumericTargetProperty lhsTarget;

	private NumericTargetProperty rhsTarget;

	public override string Name => "NumericMatch";

	private NumericMatchPredicate()
	{
	}

	public override void Link(LinkingContext context)
	{
		rhsTarget.Link(context);
		if (lhsTarget != null)
		{
			lhsTarget.Link(context);
		}
	}

	public override bool OnEvaluate(PolicyEvaluationContext context)
	{
		return operationTable[operationType]((lhsTarget != null) ? lhsTarget.Evaluate(context) : lhsValue, rhsTarget.Evaluate(context));
	}

	internal static NumericMatchPredicate Create(ConditionData conditionData, CreationContext creationContext, Loader loader)
	{
		NumericOperationType enumProperty = LoaderUtilities.GetEnumProperty<NumericOperationType>(conditionData.Properties, "operation", conditionData.Name);
		string optionalStringProperty = LoaderUtilities.GetOptionalStringProperty(conditionData.Properties, "lhsValue", conditionData.Name);
		string optionalStringProperty2 = LoaderUtilities.GetOptionalStringProperty(conditionData.Properties, "lhsTarget", conditionData.Name);
		if (optionalStringProperty == null == (optionalStringProperty2 == null))
		{
			throw new CompliancePolicyValidationException("Numeric match predicate should either contain non-null or non-empty constant value or value target.");
		}
		long result = 0L;
		if (optionalStringProperty != null && !long.TryParse(optionalStringProperty, out result))
		{
			throw new CompliancePolicyValidationException("Numeric match value must be of type long.");
		}
		NumericMatchPredicate numericMatchPredicate = new NumericMatchPredicate();
		numericMatchPredicate.operationType = enumProperty;
		numericMatchPredicate.lhsValue = result;
		numericMatchPredicate.lhsTarget = ((optionalStringProperty2 != null) ? NumericTargetProperty.Create(optionalStringProperty2, conditionData.Name) : null);
		numericMatchPredicate.rhsTarget = NumericTargetProperty.Create(LoaderUtilities.GetStringProperty(conditionData.Properties, "rhsTarget", conditionData.Name), conditionData.Name);
		return numericMatchPredicate;
	}
}
