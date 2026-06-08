using System;

namespace Microsoft.Office.Server.UserProfiles;

[Flags]
internal enum EmailNotificationOptOut
{
	AddColleagues = 2,
	All = 0x7E,
	Mention = 8,
	None = 0,
	Noteboard = 1,
	ReplyToDiscussions = 0x40,
	ReplyToMe = 0x10,
	ReplyToReply = 0x20,
	Suggestion = 4
}
