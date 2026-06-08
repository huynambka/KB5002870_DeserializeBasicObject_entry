using System;

namespace Microsoft.Office.Server.Microfeed;

[Flags]
[Obsolete("Please use SPSocialPostDefinitionDataItemType instead", false)]
public enum SPMicrofeedDataLinkTypes
{
	DateTime = 0x20,
	Document = 0x80,
	DocumentLibrary = 4,
	FollowedContentUri = 8,
	Interest = 0x200,
	None = 0,
	NumericString = 0x40,
	String = 2,
	Tag = 0x100,
	Uri = 1,
	User = 0x400
}
