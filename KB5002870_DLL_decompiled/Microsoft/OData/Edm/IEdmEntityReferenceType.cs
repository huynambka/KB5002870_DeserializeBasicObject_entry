namespace Microsoft.OData.Edm;

public interface IEdmEntityReferenceType : IEdmType, IEdmElement
{
	IEdmEntityType EntityType { get; }
}
