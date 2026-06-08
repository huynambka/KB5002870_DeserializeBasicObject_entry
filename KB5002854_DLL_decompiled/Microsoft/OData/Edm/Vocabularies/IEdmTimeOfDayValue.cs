namespace Microsoft.OData.Edm.Vocabularies;

public interface IEdmTimeOfDayValue : IEdmPrimitiveValue, IEdmValue, IEdmElement
{
	TimeOfDay Value { get; }
}
