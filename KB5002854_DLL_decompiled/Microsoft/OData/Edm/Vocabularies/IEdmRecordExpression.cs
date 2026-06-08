using System.Collections.Generic;

namespace Microsoft.OData.Edm.Vocabularies;

public interface IEdmRecordExpression : IEdmExpression, IEdmElement
{
	IEdmStructuredTypeReference DeclaredType { get; }

	IEnumerable<IEdmPropertyConstructor> Properties { get; }
}
