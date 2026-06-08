using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using Microsoft.OData.Edm;
using Microsoft.OData.Metadata;

namespace Microsoft.OData.UriParser;

public sealed class CollectionResourceFunctionCallNode : CollectionResourceNode
{
	private readonly string name;

	private readonly ReadOnlyCollection<IEdmFunction> functions;

	private readonly ReadOnlyCollection<QueryNode> parameters;

	private readonly IEdmStructuredTypeReference structuredTypeReference;

	private readonly IEdmCollectionTypeReference returnedCollectionTypeReference;

	private readonly IEdmEntitySetBase navigationSource;

	private readonly QueryNode source;

	public string Name => name;

	public IEnumerable<IEdmFunction> Functions => functions;

	public IEnumerable<QueryNode> Parameters => parameters;

	public override IEdmTypeReference ItemType => (IEdmTypeReference)(object)structuredTypeReference;

	public override IEdmCollectionTypeReference CollectionType => returnedCollectionTypeReference;

	public override IEdmStructuredTypeReference ItemStructuredType => structuredTypeReference;

	public override IEdmNavigationSource NavigationSource => (IEdmNavigationSource)(object)navigationSource;

	public QueryNode Source => source;

	internal override InternalQueryNodeKind InternalKind => InternalQueryNodeKind.CollectionResourceFunctionCall;

	public CollectionResourceFunctionCallNode(string name, IEnumerable<IEdmFunction> functions, IEnumerable<QueryNode> parameters, IEdmCollectionTypeReference returnedCollectionTypeReference, IEdmEntitySetBase navigationSource, QueryNode source)
	{
		ExceptionUtils.CheckArgumentNotNull(name, "name");
		ExceptionUtils.CheckArgumentNotNull<IEdmCollectionTypeReference>(returnedCollectionTypeReference, "returnedCollectionTypeReference");
		this.name = name;
		this.functions = new ReadOnlyCollection<IEdmFunction>((functions == null) ? new List<IEdmFunction>() : functions.ToList());
		this.parameters = new ReadOnlyCollection<QueryNode>((parameters == null) ? new List<QueryNode>() : parameters.ToList());
		this.returnedCollectionTypeReference = returnedCollectionTypeReference;
		this.navigationSource = navigationSource;
		structuredTypeReference = ExtensionMethods.ElementType(returnedCollectionTypeReference).AsStructuredOrNull();
		if (structuredTypeReference == null)
		{
			throw new ArgumentException(Strings.Nodes_EntityCollectionFunctionCallNode_ItemTypeMustBeAnEntity);
		}
		this.source = source;
	}

	public override T Accept<T>(QueryNodeVisitor<T> visitor)
	{
		ExceptionUtils.CheckArgumentNotNull(visitor, "visitor");
		return visitor.Visit(this);
	}
}
