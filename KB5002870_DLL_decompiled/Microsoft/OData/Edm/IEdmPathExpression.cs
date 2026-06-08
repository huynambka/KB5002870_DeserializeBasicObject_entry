using System.Collections.Generic;

namespace Microsoft.OData.Edm;

public interface IEdmPathExpression : IEdmExpression, IEdmElement
{
	IEnumerable<string> PathSegments { get; }

	string Path { get; }
}
