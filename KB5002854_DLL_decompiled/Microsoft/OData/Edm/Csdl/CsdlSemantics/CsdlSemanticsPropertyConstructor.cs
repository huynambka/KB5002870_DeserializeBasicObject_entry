using System;
using Microsoft.OData.Edm.Csdl.Parsing.Ast;
using Microsoft.OData.Edm.Vocabularies;

namespace Microsoft.OData.Edm.Csdl.CsdlSemantics;

internal class CsdlSemanticsPropertyConstructor : CsdlSemanticsElement, IEdmPropertyConstructor, IEdmElement
{
	private readonly CsdlPropertyValue property;

	private readonly CsdlSemanticsRecordExpression context;

	private readonly Cache<CsdlSemanticsPropertyConstructor, IEdmExpression> valueCache = new Cache<CsdlSemanticsPropertyConstructor, IEdmExpression>();

	private static readonly Func<CsdlSemanticsPropertyConstructor, IEdmExpression> ComputeValueFunc = (CsdlSemanticsPropertyConstructor me) => me.ComputeValue();

	public string Name => property.Property;

	public IEdmExpression Value => valueCache.GetValue(this, ComputeValueFunc, null);

	public override CsdlElement Element => property;

	public override CsdlSemanticsModel Model => context.Model;

	public CsdlSemanticsPropertyConstructor(CsdlPropertyValue property, CsdlSemanticsRecordExpression context)
		: base(property)
	{
		this.property = property;
		this.context = context;
	}

	private IEdmExpression ComputeValue()
	{
		return CsdlSemanticsModel.WrapExpression(property.Expression, context.BindingContext, context.Schema);
	}
}
