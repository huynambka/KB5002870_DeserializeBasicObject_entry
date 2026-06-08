using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using Microsoft.OData.Edm;

namespace Microsoft.OData.UriParser;

public sealed class SingleValueFunctionCallNode : SingleValueNode
{
	private readonly string name;

	private readonly ReadOnlyCollection<IEdmFunction> functions;

	private readonly IEnumerable<QueryNode> parameters;

	private readonly IEdmTypeReference returnedTypeReference;

	private readonly QueryNode source;

	public string Name => name;

	public IEnumerable<IEdmFunction> Functions => functions;

	public IEnumerable<QueryNode> Parameters => parameters;

	public override IEdmTypeReference TypeReference => returnedTypeReference;

	public QueryNode Source => source;

	internal override InternalQueryNodeKind InternalKind => InternalQueryNodeKind.SingleValueFunctionCall;

	public SingleValueFunctionCallNode(string name, IEnumerable<QueryNode> parameters, IEdmTypeReference returnedTypeReference)
		: this(name, null, parameters, returnedTypeReference, null)
	{
	}

	public SingleValueFunctionCallNode(string name, IEnumerable<IEdmFunction> functions, IEnumerable<QueryNode> parameters, IEdmTypeReference returnedTypeReference, QueryNode source)
	{
		ExceptionUtils.CheckArgumentNotNull(name, "name");
		this.name = name;
		this.functions = new ReadOnlyCollection<IEdmFunction>((functions != null) ? functions.ToList() : new List<IEdmFunction>());
		this.parameters = parameters ?? Enumerable.Empty<QueryNode>();
		if (returnedTypeReference != null && (EdmTypeSemantics.IsCollection(returnedTypeReference) || (!EdmTypeSemantics.IsComplex(returnedTypeReference) && !EdmTypeSemantics.IsPrimitive(returnedTypeReference) && !EdmTypeSemantics.IsEnum(returnedTypeReference))))
		{
			throw new ArgumentException(Strings.Nodes_SingleValueFunctionCallNode_ItemTypeMustBePrimitiveOrComplexOrEnum);
		}
		this.returnedTypeReference = returnedTypeReference;
		this.source = source;
	}

	public override T Accept<T>(QueryNodeVisitor<T> visitor)
	{
		ExceptionUtils.CheckArgumentNotNull(visitor, "visitor");
		return visitor.Visit(this);
	}
}
