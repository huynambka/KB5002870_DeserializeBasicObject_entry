using System.Collections.Generic;

namespace Microsoft.Ceres.Evaluation.Operators.Expressions.FunctionPlugIn;

public interface IFunctionFactory
{
	IEnumerable<FunctionClassInfoAttribute> FunctionClassInfo { get; }

	void AddFunctions(IFunctionPlugInBinder binderToAdd);

	void RemoveFunctions(IFunctionPlugInBinder binderToRemove);
}
