using System;
using System.Collections.Generic;

namespace Microsoft.OData.Edm;

public interface IEdmReference : IEdmElement
{
	Uri Uri { get; }

	IEnumerable<IEdmInclude> Includes { get; }

	IEnumerable<IEdmIncludeAnnotations> IncludeAnnotations { get; }
}
