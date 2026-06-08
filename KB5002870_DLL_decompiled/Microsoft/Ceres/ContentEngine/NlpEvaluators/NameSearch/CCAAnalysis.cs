namespace Microsoft.Ceres.ContentEngine.NlpEvaluators.NameSearch;

public enum CCAAnalysis
{
	NoAltNames,
	AltNames,
	UnSupported,
	DirtyQuery,
	DirtyName,
	ProceedToNextStage,
	Success,
	Failed
}
