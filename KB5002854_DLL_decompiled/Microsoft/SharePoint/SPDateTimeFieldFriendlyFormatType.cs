using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint;

[ClientCallableType(Name = "DateTimeFieldFriendlyFormatType")]
[SubsetCallableType]
public enum SPDateTimeFieldFriendlyFormatType
{
	Unspecified,
	Disabled,
	Relative
}
