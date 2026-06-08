namespace Microsoft.OData.Edm;

public interface IEdmTypeDefinitionReference : IEdmTypeReference, IEdmElement
{
	bool IsUnbounded { get; }

	int? MaxLength { get; }

	bool? IsUnicode { get; }

	int? Precision { get; }

	int? Scale { get; }

	int? SpatialReferenceIdentifier { get; }
}
