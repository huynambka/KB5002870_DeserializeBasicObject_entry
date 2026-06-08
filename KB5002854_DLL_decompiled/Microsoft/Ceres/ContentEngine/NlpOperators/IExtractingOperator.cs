using Microsoft.Ceres.ContentEngine.NlpOperators.OperatorProperties;

namespace Microsoft.Ceres.ContentEngine.NlpOperators;

public interface IExtractingOperator
{
	MatchOutputMode OutputMode { get; set; }
}
