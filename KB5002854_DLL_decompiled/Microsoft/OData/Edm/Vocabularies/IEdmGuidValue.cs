using System;

namespace Microsoft.OData.Edm.Vocabularies;

public interface IEdmGuidValue : IEdmPrimitiveValue, IEdmValue, IEdmElement
{
	Guid Value { get; }
}
