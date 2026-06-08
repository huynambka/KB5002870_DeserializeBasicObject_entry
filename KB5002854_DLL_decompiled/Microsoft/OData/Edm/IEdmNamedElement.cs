namespace Microsoft.OData.Edm;

public interface IEdmNamedElement : IEdmElement
{
	string Name { get; }
}
