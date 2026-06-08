using System;

namespace Microsoft.OData.Edm.Vocabularies;

public interface IEdmDateTimeOffsetValue : IEdmPrimitiveValue, IEdmValue, IEdmElement
{
	DateTimeOffset Value { get; }
}
