namespace Microsoft.Ceres.Evaluation.Operators.Graphs.Validation;

public interface IGraphValidator
{
	string Name { get; }

	bool IsFailFast { get; }

	void ValidateGraph(GraphStatus status, OperatorGraph graph);
}
