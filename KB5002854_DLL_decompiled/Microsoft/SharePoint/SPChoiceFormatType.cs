using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint;

[ClientCallableType(Name = "ChoiceFormatType")]
[SubsetCallableType]
public enum SPChoiceFormatType
{
	Dropdown,
	RadioButtons
}
