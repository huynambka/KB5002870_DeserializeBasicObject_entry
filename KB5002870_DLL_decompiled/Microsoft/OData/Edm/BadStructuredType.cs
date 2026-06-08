using System.Collections.Generic;
using System.Linq;
using Microsoft.OData.Edm.Validation;

namespace Microsoft.OData.Edm;

internal abstract class BadStructuredType : BadType, IEdmStructuredType, IEdmType, IEdmElement, IEdmCheckable
{
	public IEdmStructuredType BaseType => null;

	public IEnumerable<IEdmProperty> DeclaredProperties => Enumerable.Empty<IEdmProperty>();

	public bool IsAbstract => false;

	public bool IsOpen => false;

	protected BadStructuredType(IEnumerable<EdmError> errors)
		: base(errors)
	{
	}

	public IEdmProperty FindProperty(string name)
	{
		return null;
	}
}
