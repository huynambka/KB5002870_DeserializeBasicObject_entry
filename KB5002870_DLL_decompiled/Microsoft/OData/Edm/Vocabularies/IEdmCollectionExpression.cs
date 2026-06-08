using System.Collections.Generic;

namespace Microsoft.OData.Edm.Vocabularies;

public interface IEdmCollectionExpression : IEdmExpression, IEdmElement
{
	IEdmTypeReference DeclaredType { get; }

	IEnumerable<IEdmExpression> Elements { get; }
}
