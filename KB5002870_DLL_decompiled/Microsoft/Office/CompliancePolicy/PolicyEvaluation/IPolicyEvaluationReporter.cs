namespace Microsoft.Office.CompliancePolicy.PolicyEvaluation;

public interface IPolicyEvaluationReporter : IAuditor
{
	PolicyEvaluationContext EvaluationContext { get; set; }
}
