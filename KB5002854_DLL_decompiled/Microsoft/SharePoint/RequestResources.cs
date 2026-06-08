using System;

namespace Microsoft.SharePoint;

[Flags]
public enum RequestResources
{
	None = 0,
	UserInfoList = 1,
	WebProperties = 2,
	Features = 4,
	NavigationStructure = 8,
	RelatedFields = 0x10,
	List = 0x20
}
