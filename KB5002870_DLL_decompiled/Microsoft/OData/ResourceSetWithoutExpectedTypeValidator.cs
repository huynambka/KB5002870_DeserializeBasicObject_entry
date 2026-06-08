using Microsoft.OData.Edm;
using Microsoft.OData.Metadata;

namespace Microsoft.OData;

internal sealed class ResourceSetWithoutExpectedTypeValidator
{
	private IEdmStructuredType itemType;

	internal void ValidateResource(IEdmStructuredType resourceType)
	{
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Expected O, but got Unknown
		if (itemType == null)
		{
			itemType = resourceType;
		}
		if (!EdmElementComparer.IsEquivalentTo((IEdmType)(object)itemType, (IEdmType)(object)resourceType))
		{
			IEdmType commonBaseType = (IEdmType)(object)itemType.GetCommonBaseType(resourceType);
			if (commonBaseType == null)
			{
				throw new ODataException(Strings.ResourceSetWithoutExpectedTypeValidator_IncompatibleTypes(ExtensionMethods.FullTypeName((IEdmType)(object)resourceType), ExtensionMethods.FullTypeName((IEdmType)(object)itemType)));
			}
			itemType = (IEdmStructuredType)commonBaseType;
		}
	}
}
