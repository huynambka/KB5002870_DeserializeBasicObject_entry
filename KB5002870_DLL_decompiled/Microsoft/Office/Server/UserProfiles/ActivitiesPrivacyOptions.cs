using System;

namespace Microsoft.Office.Server.UserProfiles;

[Flags]
internal enum ActivitiesPrivacyOptions
{
	All = 0xFFF,
	AskMeAboutUpdate = 0x80,
	BirthdayCelebration = 0x10,
	BlogPost = 0x400,
	DiscussionPost = 0x800,
	FollowContent = 2,
	FollowPerson = 1,
	FollowTag = 4,
	JobTitleChange = 0x20,
	None = 0,
	NoteBoardPost = 0x100,
	RatingItem = 0x200,
	TagItem = 8,
	WorkplaceAnniversary = 0x40
}
