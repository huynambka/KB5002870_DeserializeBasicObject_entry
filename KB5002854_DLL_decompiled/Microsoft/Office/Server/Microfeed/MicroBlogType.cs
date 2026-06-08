using System;

namespace Microsoft.Office.Server.Microfeed;

[Flags]
public enum MicroBlogType
{
	ActivityEventRootPost = 0x40,
	All = 0x1FE,
	MBEProfile = 1,
	MyAllPosts = 0x1FE,
	MyRootPosts = 0x1FA,
	NonRefPosts = 0x46,
	None = 0,
	RefLike = 8,
	RefMention = 0x10,
	RefPosts = 0x1B8,
	RefReply = 0x20,
	RefTag = 0x80,
	Reference = 0x100,
	ReplyPost = 4,
	RootPost = 2,
	TheirAllPosts = 0x1EE,
	TheirRootPosts = 0x1EA
}
