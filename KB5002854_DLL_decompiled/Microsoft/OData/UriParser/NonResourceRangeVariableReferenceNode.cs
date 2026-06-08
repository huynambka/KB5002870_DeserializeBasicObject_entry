using Microsoft.OData.Edm;

namespace Microsoft.OData.UriParser;

public sealed class NonResourceRangeVariableReferenceNode : SingleValueNode
{
	private readonly string name;

	private readonly IEdmTypeReference typeReference;

	private readonly NonResourceRangeVariable rangeVariable;

	public string Name => name;

	public override IEdmTypeReference TypeReference => typeReference;

	public NonResourceRangeVariable RangeVariable => rangeVariable;

	internal override InternalQueryNodeKind InternalKind => InternalQueryNodeKind.NonResourceRangeVariableReference;

	public NonResourceRangeVariableReferenceNode(string name, NonResourceRangeVariable rangeVariable)
	{
		ExceptionUtils.CheckArgumentNotNull(name, "name");
		ExceptionUtils.CheckArgumentNotNull(rangeVariable, "rangeVariable");
		this.name = name;
		typeReference = rangeVariable.TypeReference;
		this.rangeVariable = rangeVariable;
	}

	public override T Accept<T>(QueryNodeVisitor<T> visitor)
	{
		ExceptionUtils.CheckArgumentNotNull(visitor, "visitor");
		return visitor.Visit(this);
	}
}
