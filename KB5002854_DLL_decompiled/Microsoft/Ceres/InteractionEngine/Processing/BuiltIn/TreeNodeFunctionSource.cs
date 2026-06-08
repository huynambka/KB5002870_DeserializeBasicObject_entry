using Microsoft.Ceres.CoreServices.Services.Node;
using Microsoft.Ceres.Evaluation.Operators.Expressions.FunctionPlugIn;

namespace Microsoft.Ceres.InteractionEngine.Processing.BuiltIn;

[DynamicComponent]
public class TreeNodeFunctionSource : AbstractFunctionPlugInSource
{
	public TreeNodeFunctionSource()
		: base(typeof(TreeNodeFunctionSource).Assembly)
	{
	}
}
