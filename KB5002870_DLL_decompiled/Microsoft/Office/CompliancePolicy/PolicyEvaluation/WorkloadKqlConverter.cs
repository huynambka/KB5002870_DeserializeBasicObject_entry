namespace Microsoft.Office.CompliancePolicy.PolicyEvaluation;

public delegate bool WorkloadKqlConverter(Condition condition, out string kql);
