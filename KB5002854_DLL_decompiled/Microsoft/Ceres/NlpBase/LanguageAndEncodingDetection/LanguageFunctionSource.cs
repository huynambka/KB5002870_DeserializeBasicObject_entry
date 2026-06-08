using Microsoft.Ceres.CoreServices.Services.Node;
using Microsoft.Ceres.Evaluation.Operators.Expressions.FunctionPlugIn;

namespace Microsoft.Ceres.NlpBase.LanguageAndEncodingDetection;

[DynamicComponent]
public class LanguageFunctionSource : AbstractFunctionPlugInSource
{
	public LanguageFunctionSource()
		: base(typeof(LanguageFunctionSource).Assembly)
	{
	}
}
