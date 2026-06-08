using System.Collections.Generic;
using System.Linq;

namespace Microsoft.OData.Edm.Validation;

public static class ValidationExtensionMethods
{
	public static bool IsBad(this IEdmElement element)
	{
		EdmUtil.CheckArgumentNull(element, "element");
		return element.Errors().FirstOrDefault() != null;
	}

	public static IEnumerable<EdmError> Errors(this IEdmElement element)
	{
		EdmUtil.CheckArgumentNull(element, "element");
		return InterfaceValidator.GetStructuralErrors(element);
	}

	public static IEnumerable<EdmError> TypeErrors(this IEdmTypeReference type)
	{
		EdmUtil.CheckArgumentNull(type, "type");
		return InterfaceValidator.GetStructuralErrors(type).Concat(InterfaceValidator.GetStructuralErrors(type.Definition));
	}
}
