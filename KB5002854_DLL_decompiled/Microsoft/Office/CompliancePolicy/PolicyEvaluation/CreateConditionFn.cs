namespace Microsoft.Office.CompliancePolicy.PolicyEvaluation;

public delegate Condition CreateConditionFn(ConditionData data, CreationContext context, Loader loader);
