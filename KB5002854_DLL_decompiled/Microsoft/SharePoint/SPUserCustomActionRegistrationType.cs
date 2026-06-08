using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint;

[ClientCallableType(Name = "UserCustomActionRegistrationType")]
[SubsetCallableType]
public enum SPUserCustomActionRegistrationType
{
	None,
	List,
	ContentType,
	ProgId,
	FileType
}
