using System.Collections.Generic;

namespace Microsoft.OData.Edm.Vocabularies;

public interface IEdmApplyExpression : IEdmExpression, IEdmElement
{
	IEdmFunction AppliedFunction { get; }

	IEnumerable<IEdmExpression> Arguments { get; }
}
