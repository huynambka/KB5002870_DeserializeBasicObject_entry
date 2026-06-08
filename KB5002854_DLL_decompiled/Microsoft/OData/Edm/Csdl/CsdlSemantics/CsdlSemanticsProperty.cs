using System;
using System.Collections.Generic;
using Microsoft.OData.Edm.Csdl.Parsing.Ast;
using Microsoft.OData.Edm.Vocabularies;

namespace Microsoft.OData.Edm.Csdl.CsdlSemantics;

internal class CsdlSemanticsProperty : CsdlSemanticsElement, IEdmStructuralProperty, IEdmProperty, IEdmNamedElement, IEdmVocabularyAnnotatable, IEdmElement
{
	protected CsdlProperty property;

	private readonly CsdlSemanticsStructuredTypeDefinition declaringType;

	private readonly Cache<CsdlSemanticsProperty, IEdmTypeReference> typeCache = new Cache<CsdlSemanticsProperty, IEdmTypeReference>();

	private static readonly Func<CsdlSemanticsProperty, IEdmTypeReference> ComputeTypeFunc = (CsdlSemanticsProperty me) => me.ComputeType();

	public string Name => property.Name;

	public IEdmStructuredType DeclaringType => declaringType;

	public IEdmTypeReference Type => typeCache.GetValue(this, ComputeTypeFunc, null);

	public override CsdlSemanticsModel Model => declaringType.Model;

	public string DefaultValueString => property.DefaultValue;

	public EdmPropertyKind PropertyKind => EdmPropertyKind.Structural;

	public override CsdlElement Element => property;

	public CsdlSemanticsProperty(CsdlSemanticsStructuredTypeDefinition declaringType, CsdlProperty property)
		: base(property)
	{
		this.property = property;
		this.declaringType = declaringType;
	}

	protected override IEnumerable<IEdmVocabularyAnnotation> ComputeInlineVocabularyAnnotations()
	{
		return Model.WrapInlineVocabularyAnnotations(this, declaringType.Context);
	}

	private IEdmTypeReference ComputeType()
	{
		return CsdlSemanticsModel.WrapTypeReference(declaringType.Context, property.Type);
	}
}
