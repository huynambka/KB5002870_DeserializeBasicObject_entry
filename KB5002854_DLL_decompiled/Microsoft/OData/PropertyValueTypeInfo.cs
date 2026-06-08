using Microsoft.OData.Edm;

namespace Microsoft.OData;

internal class PropertyValueTypeInfo
{
	public IEdmTypeReference TypeReference { get; private set; }

	public string FullName { get; private set; }

	public bool IsPrimitive { get; private set; }

	public bool IsComplex { get; private set; }

	public string TypeName { get; private set; }

	public EdmPrimitiveTypeKind PrimitiveTypeKind { get; private set; }

	public PropertyValueTypeInfo(string typeName, IEdmTypeReference typeReference)
	{
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		TypeName = typeName;
		TypeReference = typeReference;
		if (typeReference != null)
		{
			FullName = ExtensionMethods.FullName(typeReference);
			IsPrimitive = EdmTypeSemantics.IsPrimitive(typeReference);
			IsComplex = EdmTypeSemantics.IsComplex(typeReference);
			PrimitiveTypeKind = (EdmPrimitiveTypeKind)(IsPrimitive ? ((int)ExtensionMethods.PrimitiveKind(EdmTypeSemantics.AsPrimitive(typeReference))) : 0);
		}
	}
}
