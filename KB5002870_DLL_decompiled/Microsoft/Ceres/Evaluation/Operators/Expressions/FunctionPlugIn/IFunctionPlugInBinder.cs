using System;
using System.Collections.Generic;

namespace Microsoft.Ceres.Evaluation.Operators.Expressions.FunctionPlugIn;

public interface IFunctionPlugInBinder
{
	Func<IList<FunctionClassInfoAttribute>> FunctionBinder { get; }
}
