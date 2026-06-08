using Microsoft.Ceres.CoreServices.Services.Node;
using Microsoft.Ceres.Evaluation.Operators.Expressions.FunctionPlugIn;

namespace Microsoft.Office.Server.Search.Query.Pipeline.Processing;

[DynamicComponent]
public class QueryPipelineFunctionsSource : AbstractFunctionPlugInSource
{
	public QueryPipelineFunctionsSource()
		: base(typeof(QueryPipelineFunctionsSource).Assembly)
	{
	}
}
