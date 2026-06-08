using Microsoft.Ceres.Evaluation.DataModel;

namespace Microsoft.Ceres.NlpBase.Dictionaries;

internal class MemoryLimitExceededException : EvaluationException
{
	internal MemoryLimitExceededException(string message)
		: base(message)
	{
	}
}
