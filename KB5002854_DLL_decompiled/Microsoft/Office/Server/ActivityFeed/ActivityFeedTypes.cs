namespace Microsoft.Office.Server.ActivityFeed;

internal class ActivityFeedTypes
{
	internal string[] ActivityFeedTypeDisplayNames;

	internal static string[] ActivityFeedTypeNames;

	internal static string[] ActivityFeedTypeResourceName;

	internal const int ActivityFeedTypes_Number = 17;

	internal const string ActivityFeed_Birthday_Reminder_Type = "Birthday_Reminder";

	internal const int ActivityFeed_Birthday_Reminder_Type_Index = 1;

	internal const string ActivityFeed_Birthday_Today_Type = "Birthday_Today";

	internal const int ActivityFeed_Birthday_Today_Type_Index = 2;

	internal const string ActivityFeed_BlogUpdate_Type = "BlogUpdate";

	internal const int ActivityFeed_BlogUpdate_Type_Index = 8;

	internal const string ActivityFeed_ChangeMarker_Type = "INTERNAL_ChangeMarker";

	internal const int ActivityFeed_ChangeMarker_Type_Index = 14;

	internal const string ActivityFeed_ColleagueAddition_Type = "ColleagueAddition";

	internal const int ActivityFeed_ColleagueAddition_Type_Index = 5;

	internal const string ActivityFeed_DLMembershipChange_Type = "DLMembershipChange";

	internal const int ActivityFeed_DLMembershipChange_Type_Index = 9;

	internal const string ActivityFeed_ManagerChange_Type = "ManagerChange";

	internal const int ActivityFeed_ManagerChange_Type_Index = 7;

	internal const string ActivityFeed_NoteboardPosts_Type = "NoteboardPosts";

	internal const int ActivityFeed_NoteboardPosts_Type_Index = 11;

	internal const string ActivityFeed_ProfilePropertyChange_Type = "ProfilePropertyChange";

	internal const int ActivityFeed_ProfilePropertyChange_Type_Index = 0;

	internal const string ActivityFeed_SharingInterest_Type = "SharingInterest";

	internal const int ActivityFeed_SharingInterest_Type_Index = 13;

	internal const string ActivityFeed_SocialRatings_Type = "SocialRatings";

	internal const int ActivityFeed_SocialRatings_Type_Index = 15;

	internal const string ActivityFeed_SocialTaggingByAnyone_Type = "SocialTaggingByAnyone";

	internal const int ActivityFeed_SocialTaggingByAnyone_Type_Index = 12;

	internal const string ActivityFeed_SocialTaggingByColleague_Type = "SocialTaggingByColleague";

	internal const int ActivityFeed_SocialTaggingByColleague_Type_Index = 10;

	internal const string ActivityFeed_Status_Message_Type = "StatusMessage";

	internal const int ActivityFeed_Status_Message_Type_Index = 16;

	internal const string ActivityFeed_TitleChange_Type = "TitleChange";

	internal const int ActivityFeed_TitleChange_Type_Index = 6;

	internal const string ActivityFeed_WorkplaceAnniversary_Reminder_Type = "WorkplaceAnniversary_Reminder";

	internal const int ActivityFeed_WorkplaceAnniversary_Reminder_Type_Index = 3;

	internal const string ActivityFeed_WorkplaceAnniversary_Today_Type = "WorkplaceAnniversary_Today";

	internal const int ActivityFeed_WorkplaceAnniversary_Today_Type_Index = 4;

	internal static int[][] ActivityTypeTemplateAssociations;

	internal static int[][] TypeDuplicatesToRemove;

	internal static int[] TypeIndexesToSecurityTrim;

	internal ActivityFeedTypes()
	{
	}
}
