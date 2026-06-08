namespace Microsoft.OData.Edm.Vocabularies;

public interface IEdmValue : IEdmElement
{
	IEdmTypeReference Type { get; }

	EdmValueKind ValueKind { get; }
}
