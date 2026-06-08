using System;
using System.Collections.Generic;

namespace Microsoft.Ceres.Evaluation.Operators.Expressions.External;

[Serializable]
public class ExpressionEngineMetadata
{
	public IEnumerable<FunctionMetadata> Functions { get; private set; }

	public IEnumerable<ConstantMetadata> Constants { get; private set; }

	internal ExpressionEngineMetadata(IEnumerable<FunctionMetadata> functions, IEnumerable<ConstantMetadata> constants)
	{
		Functions = functions;
		Constants = constants;
	}
}
