using System;
using System.Collections.Generic;
using Microsoft.OData.Edm.Csdl.Parsing.Ast;
using Microsoft.OData.Edm.Vocabularies;

namespace Microsoft.OData.Edm.Csdl.CsdlSemantics;

internal class CsdlSemanticsRecordExpression : CsdlSemanticsExpression, IEdmRecordExpression, IEdmExpression, IEdmElement
{
	private readonly CsdlRecordExpression expression;

	private readonly IEdmEntityType bindingContext;

	private readonly Cache<CsdlSemanticsRecordExpression, IEdmStructuredTypeReference> declaredTypeCache = new Cache<CsdlSemanticsRecordExpression, IEdmStructuredTypeReference>();

	private static readonly Func<CsdlSemanticsRecordExpression, IEdmStructuredTypeReference> ComputeDeclaredTypeFunc = (CsdlSemanticsRecordExpression me) => me.ComputeDeclaredType();

	private readonly Cache<CsdlSemanticsRecordExpression, IEnumerable<IEdmPropertyConstructor>> propertiesCache = new Cache<CsdlSemanticsRecordExpression, IEnumerable<IEdmPropertyConstructor>>();

	private static readonly Func<CsdlSemanticsRecordExpression, IEnumerable<IEdmPropertyConstructor>> ComputePropertiesFunc = (CsdlSemanticsRecordExpression me) => me.ComputeProperties();

	public override CsdlElement Element => expression;

	public override EdmExpressionKind ExpressionKind => EdmExpressionKind.Record;

	public IEdmStructuredTypeReference DeclaredType => declaredTypeCache.GetValue(this, ComputeDeclaredTypeFunc, null);

	public IEnumerable<IEdmPropertyConstructor> Properties => propertiesCache.GetValue(this, ComputePropertiesFunc, null);

	public IEdmEntityType BindingContext => bindingContext;

	public CsdlSemanticsRecordExpression(CsdlRecordExpression expression, IEdmEntityType bindingContext, CsdlSemanticsSchema schema)
		: base(schema, expression)
	{
		this.expression = expression;
		this.bindingContext = bindingContext;
	}

	private IEnumerable<IEdmPropertyConstructor> ComputeProperties()
	{
		List<IEdmPropertyConstructor> list = new List<IEdmPropertyConstructor>();
		foreach (CsdlPropertyValue propertyValue in expression.PropertyValues)
		{
			list.Add(new CsdlSemanticsPropertyConstructor(propertyValue, this));
		}
		return list;
	}

	private IEdmStructuredTypeReference ComputeDeclaredType()
	{
		if (expression.Type == null)
		{
			return null;
		}
		return CsdlSemanticsModel.WrapTypeReference(base.Schema, expression.Type).AsStructured();
	}
}
