using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using Microsoft.OData.Edm;

namespace Microsoft.OData.UriParser;

public sealed class CollectionFunctionCallNode : CollectionNode
{
	private readonly string name;

	private readonly ReadOnlyCollection<IEdmFunction> functions;

	private readonly ReadOnlyCollection<QueryNode> parameters;

	private readonly IEdmTypeReference itemType;

	private readonly IEdmCollectionTypeReference returnedCollectionType;

	private readonly QueryNode source;

	public string Name => name;

	public IEnumerable<IEdmFunction> Functions => functions;

	public IEnumerable<QueryNode> Parameters => parameters;

	public override IEdmTypeReference ItemType => itemType;

	public override IEdmCollectionTypeReference CollectionType => returnedCollectionType;

	public QueryNode Source => source;

	internal override InternalQueryNodeKind InternalKind => InternalQueryNodeKind.CollectionFunctionCall;

	public CollectionFunctionCallNode(string name, IEnumerable<IEdmFunction> functions, IEnumerable<QueryNode> parameters, IEdmCollectionTypeReference returnedCollectionType, QueryNode source)
	{
		ExceptionUtils.CheckArgumentNotNull(name, "name");
		ExceptionUtils.CheckArgumentNotNull<IEdmCollectionTypeReference>(returnedCollectionType, "returnedCollectionType");
		this.name = name;
		this.functions = new ReadOnlyCollection<IEdmFunction>((functions == null) ? new List<IEdmFunction>() : functions.ToList());
		this.parameters = new ReadOnlyCollection<QueryNode>((parameters == null) ? new List<QueryNode>() : parameters.ToList());
		this.returnedCollectionType = returnedCollectionType;
		itemType = ExtensionMethods.ElementType(returnedCollectionType);
		if (!EdmTypeSemantics.IsPrimitive(itemType) && !EdmTypeSemantics.IsComplex(itemType) && !EdmTypeSemantics.IsEnum(itemType))
		{
			throw new ArgumentException(Strings.Nodes_CollectionFunctionCallNode_ItemTypeMustBePrimitiveOrComplexOrEnum);
		}
		this.source = source;
	}

	public override T Accept<T>(QueryNodeVisitor<T> visitor)
	{
		ExceptionUtils.CheckArgumentNotNull(visitor, "visitor");
		return visitor.Visit(this);
	}
}
