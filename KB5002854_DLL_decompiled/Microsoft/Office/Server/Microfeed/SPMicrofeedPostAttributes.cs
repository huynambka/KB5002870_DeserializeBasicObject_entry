using System;

namespace Microsoft.Office.Server.Microfeed;

[Flags]
public enum SPMicrofeedPostAttributes
{
	CanDelete = 0x20,
	CanFollowUp = 0x8000,
	CanHaveAttachments = 0x200,
	CanLike = 0x40,
	CanLock = 0x100,
	CanReply = 0x10,
	EnablePeopleList = 0x80,
	IsDefault = 2,
	IsEnabled = 4,
	IsNotification = 0x4000,
	IsPrivate = 1,
	IsUserPost = 8,
	None = 0,
	PersistToCache = 0x2000,
	PersistToPublishedFeed = 0x1000,
	RenderPostAuthorImage = 0x400,
	SmallImageSizePreferred = 0x800
}
