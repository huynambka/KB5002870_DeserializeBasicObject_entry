using System;
using Microsoft.OData.Edm;

namespace Microsoft.OData.UriParser;

public sealed class NonResourceRangeVariable : RangeVariable
{
	private readonly string name;

	private readonly CollectionNode collectionNode;

	private readonly IEdmTypeReference typeReference;

	public override string Name => name;

	public override IEdmTypeReference TypeReference => typeReference;

	public CollectionNode CollectionNode => collectionNode;

	public override int Kind => 1;

	public NonResourceRangeVariable(string name, IEdmTypeReference typeReference, CollectionNode collectionNode)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		ExceptionUtils.CheckArgumentNotNull(name, "name");
		this.name = name;
		if (typeReference != null && EdmTypeSemantics.IsStructured(typeReference.Definition.TypeKind))
		{
			throw new ArgumentException(Strings.Nodes_NonentityParameterQueryNodeWithEntityType(ExtensionMethods.FullName(typeReference)));
		}
		this.typeReference = typeReference;
		this.collectionNode = collectionNode;
	}
}
