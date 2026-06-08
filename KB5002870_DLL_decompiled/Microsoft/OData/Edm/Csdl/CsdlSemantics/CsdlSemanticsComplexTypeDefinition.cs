using System;
using Microsoft.OData.Edm.Csdl.Parsing.Ast;
using Microsoft.OData.Edm.Vocabularies;

namespace Microsoft.OData.Edm.Csdl.CsdlSemantics;

internal class CsdlSemanticsComplexTypeDefinition : CsdlSemanticsStructuredTypeDefinition, IEdmComplexType, IEdmStructuredType, IEdmSchemaType, IEdmSchemaElement, IEdmNamedElement, IEdmVocabularyAnnotatable, IEdmType, IEdmElement
{
	private readonly CsdlComplexType complex;

	private readonly Cache<CsdlSemanticsComplexTypeDefinition, IEdmComplexType> baseTypeCache = new Cache<CsdlSemanticsComplexTypeDefinition, IEdmComplexType>();

	private static readonly Func<CsdlSemanticsComplexTypeDefinition, IEdmComplexType> ComputeBaseTypeFunc = (CsdlSemanticsComplexTypeDefinition me) => me.ComputeBaseType();

	private static readonly Func<CsdlSemanticsComplexTypeDefinition, IEdmComplexType> OnCycleBaseTypeFunc = (CsdlSemanticsComplexTypeDefinition me) => new CyclicComplexType(me.GetCyclicBaseTypeName(me.complex.BaseTypeName), me.Location);

	public override IEdmStructuredType BaseType => baseTypeCache.GetValue(this, ComputeBaseTypeFunc, OnCycleBaseTypeFunc);

	public override EdmTypeKind TypeKind => EdmTypeKind.Complex;

	public override bool IsAbstract => complex.IsAbstract;

	public override bool IsOpen => complex.IsOpen;

	public string Name => complex.Name;

	protected override CsdlStructuredType MyStructured => complex;

	public CsdlSemanticsComplexTypeDefinition(CsdlSemanticsSchema context, CsdlComplexType complex)
		: base(context, complex)
	{
		this.complex = complex;
	}

	private IEdmComplexType ComputeBaseType()
	{
		if (complex.BaseTypeName != null)
		{
			IEdmComplexType edmComplexType = base.Context.FindType(complex.BaseTypeName) as IEdmComplexType;
			_ = edmComplexType?.BaseType;
			return edmComplexType ?? new UnresolvedComplexType(base.Context.UnresolvedName(complex.BaseTypeName), base.Location);
		}
		return null;
	}
}
