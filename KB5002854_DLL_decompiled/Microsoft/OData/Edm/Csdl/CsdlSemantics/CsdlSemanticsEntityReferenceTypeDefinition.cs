using System;
using Microsoft.OData.Edm.Csdl.Parsing.Ast;

namespace Microsoft.OData.Edm.Csdl.CsdlSemantics;

internal class CsdlSemanticsEntityReferenceTypeDefinition : CsdlSemanticsTypeDefinition, IEdmEntityReferenceType, IEdmType, IEdmElement
{
	private readonly CsdlSemanticsSchema schema;

	private readonly Cache<CsdlSemanticsEntityReferenceTypeDefinition, IEdmEntityType> entityTypeCache = new Cache<CsdlSemanticsEntityReferenceTypeDefinition, IEdmEntityType>();

	private static readonly Func<CsdlSemanticsEntityReferenceTypeDefinition, IEdmEntityType> ComputeEntityTypeFunc = (CsdlSemanticsEntityReferenceTypeDefinition me) => me.ComputeEntityType();

	private readonly CsdlEntityReferenceType entityTypeReference;

	public override EdmTypeKind TypeKind => EdmTypeKind.EntityReference;

	public IEdmEntityType EntityType => entityTypeCache.GetValue(this, ComputeEntityTypeFunc, null);

	public override CsdlElement Element => entityTypeReference;

	public override CsdlSemanticsModel Model => schema.Model;

	public CsdlSemanticsEntityReferenceTypeDefinition(CsdlSemanticsSchema schema, CsdlEntityReferenceType entityTypeReference)
		: base(entityTypeReference)
	{
		this.schema = schema;
		this.entityTypeReference = entityTypeReference;
	}

	private IEdmEntityType ComputeEntityType()
	{
		IEdmTypeReference type = CsdlSemanticsModel.WrapTypeReference(schema, entityTypeReference.EntityType);
		if (type.TypeKind() != EdmTypeKind.Entity)
		{
			return new UnresolvedEntityType(schema.UnresolvedName(type.FullName()), base.Location);
		}
		return type.AsEntity().EntityDefinition();
	}
}
