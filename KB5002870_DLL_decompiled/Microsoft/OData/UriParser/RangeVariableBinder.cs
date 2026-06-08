using System.Linq;

namespace Microsoft.OData.UriParser;

internal sealed class RangeVariableBinder
{
	internal static SingleValueNode BindRangeVariableToken(RangeVariableToken rangeVariableToken, BindingState state)
	{
		ExceptionUtils.CheckArgumentNotNull(rangeVariableToken, "rangeVariableToken");
		RangeVariable rangeVariable = state.RangeVariables.SingleOrDefault((RangeVariable p) => p.Name == rangeVariableToken.Name);
		if (rangeVariable == null)
		{
			throw new ODataException(Strings.MetadataBinder_ParameterNotInScope(rangeVariableToken.Name));
		}
		return NodeFactory.CreateRangeVariableReferenceNode(rangeVariable);
	}
}
