using System;

namespace Microsoft.SharePoint.Publishing;

[Flags]
public enum NodeTypes
{
	None = 0,
	Area = 1,
	Page = 2,
	List = 4,
	ListItem = 8,
	PageLayout = 0x10,
	Heading = 0x20,
	AuthoredLinkToPage = 0x40,
	AuthoredLinkToWeb = 0x80,
	AuthoredLinkPlain = 0x100,
	Custom = 0x200,
	Error = 0x400,
	AuthoredLink = 0x1C0,
	Default = 0x1E3,
	All = 0x3FF
}
