using System.Collections.Generic;
using Microsoft.OData.Edm.Validation;

namespace Microsoft.OData.Edm;

public interface IEdmCheckable
{
	IEnumerable<EdmError> Errors { get; }
}
