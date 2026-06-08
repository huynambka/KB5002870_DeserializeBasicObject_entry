using System;
using System.Collections.Generic;
using Microsoft.OData.Edm.Csdl.Parsing.Ast;
using Microsoft.OData.Edm.Vocabularies;

namespace Microsoft.OData.Edm.Csdl.CsdlSemantics;

internal class CsdlSemanticsCollectionExpression : CsdlSemanticsExpression, IEdmCollectionExpression, IEdmExpression, IEdmElement
{
	private readonly CsdlCollectionExpression expression;

	private readonly IEdmEntityType bindingContext;

	private readonly Cache<CsdlSemanticsCollectionExpression, IEdmTypeReference> declaredTypeCache = new Cache<CsdlSemanticsCollectionExpression, IEdmTypeReference>();

	private static readonly Func<CsdlSemanticsCollectionExpression, IEdmTypeReference> ComputeDeclaredTypeFunc = (CsdlSemanticsCollectionExpression me) => me.ComputeDeclaredType();

	private readonly Cache<CsdlSemanticsCollectionExpression, IEnumerable<IEdmExpression>> elementsCache = new Cache<CsdlSemanticsCollectionExpression, IEnumerable<IEdmExpression>>();

	private static readonly Func<CsdlSemanticsCollectionExpression, IEnumerable<IEdmExpression>> ComputeElementsFunc = (CsdlSemanticsCollectionExpression me) => me.ComputeElements();

	public override CsdlElement Element => expression;

	public override EdmExpressionKind ExpressionKind => EdmExpressionKind.Collection;

	public IEdmTypeReference DeclaredType => declaredTypeCache.GetValue(this, ComputeDeclaredTypeFunc, null);

	public IEnumerable<IEdmExpression> Elements => elementsCache.GetValue(this, ComputeElementsFunc, null);

	public CsdlSemanticsCollectionExpression(CsdlCollectionExpression expression, IEdmEntityType bindingContext, CsdlSemanticsSchema schema)
		: base(schema, expression)
	{
		this.expression = expression;
		this.bindingContext = bindingContext;
	}

	private IEnumerable<IEdmExpression> ComputeElements()
	{
		List<IEdmExpression> list = new List<IEdmExpression>();
		foreach (CsdlExpressionBase elementValue in expression.ElementValues)
		{
			list.Add(CsdlSemanticsModel.WrapExpression(elementValue, bindingContext, base.Schema));
		}
		return list;
	}

	private IEdmTypeReference ComputeDeclaredType()
	{
		if (expression.Type == null)
		{
			return null;
		}
		return CsdlSemanticsModel.WrapTypeReference(base.Schema, expression.Type);
	}
}
