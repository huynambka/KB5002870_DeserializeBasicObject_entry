using Microsoft.OData.Edm;

namespace Microsoft.OData.UriParser;

public sealed class OrderByClause
{
	private readonly SingleValueNode expression;

	private readonly OrderByDirection direction;

	private readonly RangeVariable rangeVariable;

	private readonly OrderByClause thenBy;

	public OrderByClause ThenBy => thenBy;

	public SingleValueNode Expression => expression;

	public OrderByDirection Direction => direction;

	public RangeVariable RangeVariable => rangeVariable;

	public IEdmTypeReference ItemType => RangeVariable.TypeReference;

	public OrderByClause(OrderByClause thenBy, SingleValueNode expression, OrderByDirection direction, RangeVariable rangeVariable)
	{
		ExceptionUtils.CheckArgumentNotNull(expression, "expression");
		ExceptionUtils.CheckArgumentNotNull(rangeVariable, "parameter");
		this.thenBy = thenBy;
		this.expression = expression;
		this.direction = direction;
		this.rangeVariable = rangeVariable;
	}
}
