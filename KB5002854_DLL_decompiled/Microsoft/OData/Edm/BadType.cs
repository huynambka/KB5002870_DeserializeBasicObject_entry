using System.Collections.Generic;
using System.Linq;
using Microsoft.OData.Edm.Validation;

namespace Microsoft.OData.Edm;

internal class BadType : BadElement, IEdmType, IEdmElement
{
	public virtual EdmTypeKind TypeKind => EdmTypeKind.None;

	public BadType(IEnumerable<EdmError> errors)
		: base(errors)
	{
	}

	public override string ToString()
	{
		EdmError edmError = base.Errors.FirstOrDefault();
		string text = ((edmError != null) ? (edmError.ErrorCode.ToString() + ":") : "");
		return text + this.ToTraceString();
	}
}
