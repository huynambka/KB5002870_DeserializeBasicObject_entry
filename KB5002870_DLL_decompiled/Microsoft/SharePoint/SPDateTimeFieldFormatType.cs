using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint;

[ClientCallableType(Name = "DateTimeFieldFormatType")]
[SubsetCallableType]
public enum SPDateTimeFieldFormatType
{
	DateOnly,
	DateTime
}
