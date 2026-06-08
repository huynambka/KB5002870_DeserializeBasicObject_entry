using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using Microsoft.OData.Edm;

namespace Microsoft.OData.UriParser;

public sealed class SingleResourceFunctionCallNode : SingleResourceNode
{
	private readonly string name;

	private readonly ReadOnlyCollection<IEdmFunction> functions;

	private readonly IEnumerable<QueryNode> parameters;

	private readonly IEdmStructuredTypeReference returnedStructuredTypeReference;

	private readonly IEdmNavigationSource navigationSource;

	private readonly QueryNode source;

	public string Name => name;

	public IEnumerable<IEdmFunction> Functions => functions;

	public IEnumerable<QueryNode> Parameters => parameters;

	public override IEdmTypeReference TypeReference => (IEdmTypeReference)(object)returnedStructuredTypeReference;

	public override IEdmNavigationSource NavigationSource => navigationSource;

	public override IEdmStructuredTypeReference StructuredTypeReference => returnedStructuredTypeReference;

	public QueryNode Source => source;

	internal override InternalQueryNodeKind InternalKind => InternalQueryNodeKind.SingleResourceFunctionCall;

	public SingleResourceFunctionCallNode(string name, IEnumerable<QueryNode> parameters, IEdmStructuredTypeReference returnedStructuredTypeReference, IEdmNavigationSource navigationSource)
		: this(name, null, parameters, returnedStructuredTypeReference, navigationSource, null)
	{
	}

	public SingleResourceFunctionCallNode(string name, IEnumerable<IEdmFunction> functions, IEnumerable<QueryNode> parameters, IEdmStructuredTypeReference returnedStructuredTypeReference, IEdmNavigationSource navigationSource, QueryNode source)
	{
		ExceptionUtils.CheckArgumentNotNull(name, "name");
		ExceptionUtils.CheckArgumentNotNull<IEdmStructuredTypeReference>(returnedStructuredTypeReference, "returnedStructuredTypeReference");
		this.name = name;
		this.functions = new ReadOnlyCollection<IEdmFunction>((functions != null) ? functions.ToList() : new List<IEdmFunction>());
		this.parameters = new ReadOnlyCollection<QueryNode>((parameters == null) ? new List<QueryNode>() : parameters.ToList());
		this.returnedStructuredTypeReference = returnedStructuredTypeReference;
		this.navigationSource = navigationSource;
		this.source = source;
	}

	public override T Accept<T>(QueryNodeVisitor<T> visitor)
	{
		ExceptionUtils.CheckArgumentNotNull(visitor, "visitor");
		return visitor.Visit(this);
	}
}
