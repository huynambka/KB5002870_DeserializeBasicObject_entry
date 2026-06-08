namespace Microsoft.OData.Edm.Vocabularies;

public interface IEdmPropertyValue : IEdmDelayedValue
{
	string Name { get; }
}
