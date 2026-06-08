namespace Microsoft.Ceres.Evaluation.Operators.Compound;

public interface ICompoundOperator
{
	ReplacementSpecification Replacement { get; }

	bool IsReplaced { get; }
}
