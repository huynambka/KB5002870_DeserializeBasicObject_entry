using System.Collections.Generic;

namespace Microsoft.OData.Edm.Vocabularies;

public interface IEdmStructuredValue : IEdmValue, IEdmElement
{
	IEnumerable<IEdmPropertyValue> PropertyValues { get; }

	IEdmPropertyValue FindPropertyValue(string propertyName);
}
