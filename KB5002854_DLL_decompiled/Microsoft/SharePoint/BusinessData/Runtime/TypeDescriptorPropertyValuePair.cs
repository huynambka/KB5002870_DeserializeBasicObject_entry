using Microsoft.BusinessData.MetadataModel;

namespace Microsoft.SharePoint.BusinessData.Runtime;

internal struct TypeDescriptorPropertyValuePair
{
	internal ITypeDescriptor TypeDescriptor { get; set; }

	internal object PropertyValue { get; set; }
}
