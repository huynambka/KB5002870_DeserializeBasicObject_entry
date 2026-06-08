namespace Microsoft.Ceres.NlpBase.WordBreaker;

public enum WordBreakerProcessingStatus
{
	Complete,
	ConsumerAbort,
	AnnotationLimitExceeded,
	InputLimitExceeded,
	InternalError
}
