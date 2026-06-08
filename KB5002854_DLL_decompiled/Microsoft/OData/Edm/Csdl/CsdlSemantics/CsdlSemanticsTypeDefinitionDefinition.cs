using System;
using System.Collections.Generic;
using Microsoft.OData.Edm.Csdl.Parsing.Ast;
using Microsoft.OData.Edm.Vocabularies;

namespace Microsoft.OData.Edm.Csdl.CsdlSemantics;

internal class CsdlSemanticsTypeDefinitionDefinition : CsdlSemanticsTypeDefinition, IEdmTypeDefinition, IEdmSchemaType, IEdmSchemaElement, IEdmNamedElement, IEdmVocabularyAnnotatable, IEdmType, IEdmElement
{
	private readonly CsdlSemanticsSchema context;

	private readonly CsdlTypeDefinition typeDefinition;

	private readonly Cache<CsdlSemanticsTypeDefinitionDefinition, IEdmPrimitiveType> underlyingTypeCache = new Cache<CsdlSemanticsTypeDefinitionDefinition, IEdmPrimitiveType>();

	private static readonly Func<CsdlSemanticsTypeDefinitionDefinition, IEdmPrimitiveType> ComputeUnderlyingTypeFunc = (CsdlSemanticsTypeDefinitionDefinition me) => me.ComputeUnderlyingType();

	IEdmPrimitiveType IEdmTypeDefinition.UnderlyingType => underlyingTypeCache.GetValue(this, ComputeUnderlyingTypeFunc, null);

	EdmSchemaElementKind IEdmSchemaElement.SchemaElementKind => EdmSchemaElementKind.TypeDefinition;

	public string Namespace => context.Namespace;

	string IEdmNamedElement.Name => typeDefinition.Name;

	public override EdmTypeKind TypeKind => EdmTypeKind.TypeDefinition;

	public override CsdlSemanticsModel Model => context.Model;

	public override CsdlElement Element => typeDefinition;

	public CsdlSemanticsTypeDefinitionDefinition(CsdlSemanticsSchema context, CsdlTypeDefinition typeDefinition)
		: base(typeDefinition)
	{
		this.context = context;
		this.typeDefinition = typeDefinition;
	}

	protected override IEnumerable<IEdmVocabularyAnnotation> ComputeInlineVocabularyAnnotations()
	{
		return Model.WrapInlineVocabularyAnnotations(this, context);
	}

	private IEdmPrimitiveType ComputeUnderlyingType()
	{
		if (typeDefinition.UnderlyingTypeName != null)
		{
			EdmPrimitiveTypeKind primitiveTypeKind = EdmCoreModel.Instance.GetPrimitiveTypeKind(typeDefinition.UnderlyingTypeName);
			if (primitiveTypeKind == EdmPrimitiveTypeKind.None)
			{
				return new UnresolvedPrimitiveType(typeDefinition.UnderlyingTypeName, base.Location);
			}
			return EdmCoreModel.Instance.GetPrimitiveType(primitiveTypeKind);
		}
		return EdmCoreModel.Instance.GetPrimitiveType(EdmPrimitiveTypeKind.Int32);
	}
}
