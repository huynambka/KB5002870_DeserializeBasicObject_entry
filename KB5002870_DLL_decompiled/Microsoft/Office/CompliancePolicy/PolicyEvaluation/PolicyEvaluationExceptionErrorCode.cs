namespace Microsoft.Office.CompliancePolicy.PolicyEvaluation;

public enum PolicyEvaluationExceptionErrorCode
{
	GenericError,
	ClassificationInvalidMinCount,
	ClassificationInvalidMaxCount,
	ClassificationInconsistentMinMaxCount,
	ClassificationInvalidMinConfidence,
	ClassificationInvalidMaxConfidence,
	ClassificationInconsistentMinMaxConfidence,
	ClassificationInvalidOperator,
	ClassificationGroupNameCannotBeEmpty,
	ClassificationInvalidNumericalValue
}
