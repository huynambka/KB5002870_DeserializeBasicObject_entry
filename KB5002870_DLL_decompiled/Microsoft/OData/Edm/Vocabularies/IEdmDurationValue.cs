using System;

namespace Microsoft.OData.Edm.Vocabularies;

public interface IEdmDurationValue : IEdmPrimitiveValue, IEdmValue, IEdmElement
{
	TimeSpan Value { get; }
}
