using System.Collections.Generic;
using Microsoft.OData.Edm.Validation;

namespace Microsoft.OData.Edm;

internal class BadEdmEnumMemberValue : BadElement, IEdmEnumMemberValue, IEdmElement
{
	public long Value => 0L;

	public BadEdmEnumMemberValue(IEnumerable<EdmError> errors)
		: base(errors)
	{
	}
}
