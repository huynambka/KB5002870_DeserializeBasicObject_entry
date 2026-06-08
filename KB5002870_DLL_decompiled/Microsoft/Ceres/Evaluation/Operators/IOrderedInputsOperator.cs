using System.Collections.Generic;

namespace Microsoft.Ceres.Evaluation.Operators;

public interface IOrderedInputsOperator
{
	IList<string> InputOrder { get; set; }

	IEnumerable<int> OrderedInputs { get; }
}
