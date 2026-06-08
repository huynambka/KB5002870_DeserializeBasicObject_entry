using Microsoft.OData.Edm;

namespace Microsoft.OData.UriParser;

public sealed class FilterClause
{
	private readonly SingleValueNode expression;

	private readonly RangeVariable rangeVariable;

	public SingleValueNode Expression => expression;

	public RangeVariable RangeVariable => rangeVariable;

	public IEdmTypeReference ItemType => RangeVariable.TypeReference;

	public FilterClause(SingleValueNode expression, RangeVariable rangeVariable)
	{
		ExceptionUtils.CheckArgumentNotNull(expression, "expression");
		ExceptionUtils.CheckArgumentNotNull(rangeVariable, "parameter");
		this.expression = expression;
		this.rangeVariable = rangeVariable;
	}
}
