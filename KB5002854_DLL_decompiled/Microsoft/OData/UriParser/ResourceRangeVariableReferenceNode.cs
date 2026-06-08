using Microsoft.OData.Edm;

namespace Microsoft.OData.UriParser;

public sealed class ResourceRangeVariableReferenceNode : SingleResourceNode
{
	private readonly string name;

	private readonly IEdmStructuredTypeReference structuredTypeReference;

	private readonly ResourceRangeVariable rangeVariable;

	private readonly IEdmNavigationSource navigationSource;

	public string Name => name;

	public override IEdmTypeReference TypeReference => (IEdmTypeReference)(object)structuredTypeReference;

	public ResourceRangeVariable RangeVariable => rangeVariable;

	public override IEdmNavigationSource NavigationSource => navigationSource;

	public override IEdmStructuredTypeReference StructuredTypeReference => structuredTypeReference;

	internal override InternalQueryNodeKind InternalKind => InternalQueryNodeKind.ResourceRangeVariableReference;

	public ResourceRangeVariableReferenceNode(string name, ResourceRangeVariable rangeVariable)
	{
		ExceptionUtils.CheckArgumentNotNull(name, "name");
		ExceptionUtils.CheckArgumentNotNull(rangeVariable, "rangeVariable");
		this.name = name;
		navigationSource = rangeVariable.NavigationSource;
		structuredTypeReference = rangeVariable.StructuredTypeReference;
		this.rangeVariable = rangeVariable;
	}

	public override T Accept<T>(QueryNodeVisitor<T> visitor)
	{
		ExceptionUtils.CheckArgumentNotNull(visitor, "visitor");
		return visitor.Visit(this);
	}
}
