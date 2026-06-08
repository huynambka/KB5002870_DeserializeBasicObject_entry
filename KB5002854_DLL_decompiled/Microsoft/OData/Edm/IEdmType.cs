namespace Microsoft.OData.Edm;

public interface IEdmType : IEdmElement
{
	EdmTypeKind TypeKind { get; }
}
