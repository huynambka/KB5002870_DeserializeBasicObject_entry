using Microsoft.OData.Edm;

namespace Microsoft.OData.UriParser.Aggregation;

public sealed class AggregateExpression
{
	private readonly AggregationMethod method;

	private readonly SingleValueNode expression;

	private readonly string alias;

	private readonly IEdmTypeReference typeReference;

	public SingleValueNode Expression => expression;

	public AggregationMethod Method => method;

	public string Alias => alias;

	public IEdmTypeReference TypeReference => typeReference;

	public AggregateExpression(SingleValueNode expression, AggregationMethod method, string alias, IEdmTypeReference typeReference)
	{
		ExceptionUtils.CheckArgumentNotNull(expression, "expression");
		ExceptionUtils.CheckArgumentNotNull(alias, "alias");
		ExceptionUtils.CheckArgumentNotNull<IEdmTypeReference>(typeReference, "typeReference");
		this.expression = expression;
		this.method = method;
		this.alias = alias;
		this.typeReference = typeReference;
	}
}
