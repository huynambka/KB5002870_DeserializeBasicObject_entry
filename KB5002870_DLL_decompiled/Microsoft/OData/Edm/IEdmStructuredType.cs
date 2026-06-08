using System.Collections.Generic;

namespace Microsoft.OData.Edm;

public interface IEdmStructuredType : IEdmType, IEdmElement
{
	bool IsAbstract { get; }

	bool IsOpen { get; }

	IEdmStructuredType BaseType { get; }

	IEnumerable<IEdmProperty> DeclaredProperties { get; }

	IEdmProperty FindProperty(string name);
}
