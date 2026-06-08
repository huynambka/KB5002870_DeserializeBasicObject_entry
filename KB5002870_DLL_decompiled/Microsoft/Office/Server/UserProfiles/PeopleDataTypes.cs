using System;

namespace Microsoft.Office.Server.UserProfiles;

[Flags]
public enum PeopleDataTypes
{
	FollowSuggestions = 4,
	Followers = 2,
	Following = 1,
	FollowingCount = 8,
	IsFollowing = 0x10,
	IsFollowingAndFollowed = 0x20,
	None = 0
}
