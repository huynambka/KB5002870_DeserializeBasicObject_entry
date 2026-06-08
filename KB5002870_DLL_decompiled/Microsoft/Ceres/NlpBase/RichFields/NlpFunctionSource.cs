using Microsoft.Ceres.CoreServices.Services.Node;
using Microsoft.Ceres.Evaluation.Operators.Expressions.FunctionPlugIn;

namespace Microsoft.Ceres.NlpBase.RichFields;

[DynamicComponent]
public class NlpFunctionSource : AbstractFunctionPlugInSource
{
	public NlpFunctionSource()
		: base(typeof(NlpFunctionSource).Assembly)
	{
	}
}
