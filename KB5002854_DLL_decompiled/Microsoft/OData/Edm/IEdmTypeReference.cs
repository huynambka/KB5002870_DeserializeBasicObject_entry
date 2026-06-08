namespace Microsoft.OData.Edm;

public interface IEdmTypeReference : IEdmElement
{
	bool IsNullable { get; }

	IEdmType Definition { get; }
}
