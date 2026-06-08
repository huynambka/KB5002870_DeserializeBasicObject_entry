using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint;

[ClientCallableType(Name = "UrlFieldFormatType", ServerTypeId = "{7A5CDEE8-6380-4dbd-93F6-1E2E625EC05B}")]
[SubsetCallableType]
public enum SPUrlFieldFormatType
{
	Hyperlink,
	Image
}
