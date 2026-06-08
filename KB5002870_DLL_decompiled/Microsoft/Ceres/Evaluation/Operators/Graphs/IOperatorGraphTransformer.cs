namespace Microsoft.Ceres.Evaluation.Operators.Graphs;

public interface IOperatorGraphTransformer<TOperatorGraph> where TOperatorGraph : OperatorGraph
{
	void Transform(TOperatorGraph source);
}
