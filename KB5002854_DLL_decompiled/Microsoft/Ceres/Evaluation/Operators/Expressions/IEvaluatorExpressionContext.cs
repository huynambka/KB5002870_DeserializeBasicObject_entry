namespace Microsoft.Ceres.Evaluation.Operators.Expressions;

public interface IEvaluatorExpressionContext
{
	string FlowName { get; }

	long SequenceId { get; }

	string GetProperty(string name);
}
