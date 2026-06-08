using System;
using Microsoft.OData.Edm.Csdl.Parsing.Ast;

namespace Microsoft.OData.Edm.Csdl.CsdlSemantics;

internal class CsdlSemanticsCollectionTypeDefinition : CsdlSemanticsTypeDefinition, IEdmCollectionType, IEdmType, IEdmElement
{
	private readonly CsdlSemanticsSchema schema;

	private readonly CsdlCollectionType collection;

	private readonly Cache<CsdlSemanticsCollectionTypeDefinition, IEdmTypeReference> elementTypeCache = new Cache<CsdlSemanticsCollectionTypeDefinition, IEdmTypeReference>();

	private static readonly Func<CsdlSemanticsCollectionTypeDefinition, IEdmTypeReference> ComputeElementTypeFunc = (CsdlSemanticsCollectionTypeDefinition me) => me.ComputeElementType();

	public override EdmTypeKind TypeKind => EdmTypeKind.Collection;

	public IEdmTypeReference ElementType => elementTypeCache.GetValue(this, ComputeElementTypeFunc, null);

	public override CsdlSemanticsModel Model => schema.Model;

	public override CsdlElement Element => collection;

	public CsdlSemanticsCollectionTypeDefinition(CsdlSemanticsSchema schema, CsdlCollectionType collection)
		: base(collection)
	{
		this.collection = collection;
		this.schema = schema;
	}

	private IEdmTypeReference ComputeElementType()
	{
		return CsdlSemanticsModel.WrapTypeReference(schema, collection.ElementType);
	}
}
