namespace Microsoft.OData.Edm;

public interface IEdmCollectionType : IEdmType, IEdmElement
{
	IEdmTypeReference ElementType { get; }
}
