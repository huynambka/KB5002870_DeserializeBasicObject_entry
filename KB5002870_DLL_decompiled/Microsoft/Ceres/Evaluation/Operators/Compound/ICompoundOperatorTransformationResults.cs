using System.Collections.Generic;

namespace Microsoft.Ceres.Evaluation.Operators.Compound;

public interface ICompoundOperatorTransformationResults
{
	IList<OperatorBase> GetAllCreatedOperators(string label);

	IList<OperatorBase> GetAllCreatedOperators(OperatorBase op);

	IEnumerable<string> GetNamespaceMappings(string graphNamespace);
}
