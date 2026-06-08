using System.Collections.Generic;
using System.Linq;
using Microsoft.OData.Edm.Vocabularies;

namespace Microsoft.OData.Edm.Csdl.CsdlSemantics;

internal class CsdlSemanticsDirectValueAnnotationsManager : EdmDirectValueAnnotationsManager
{
	protected override IEnumerable<IEdmDirectValueAnnotation> GetAttachedAnnotations(IEdmElement element)
	{
		if (element is CsdlSemanticsElement csdlSemanticsElement)
		{
			return csdlSemanticsElement.DirectValueAnnotations;
		}
		return Enumerable.Empty<IEdmDirectValueAnnotation>();
	}
}
