namespace Microsoft.Office.Server.Search.DelveApi.DataModel.InternalTypes;

internal enum NavigationProperty
{
	None = 0,
	UserPeers = 1,
	UserDirects = 2,
	UserManagers = 4,
	UserWorkingWith = 8,
	UserCommonColleagues = 0x10,
	UserRelatedPeople = 0x20,
	UserBoards = 0x40,
	UserBoardItems = 0x80,
	UserBoardItemTidbit = 0x100,
	UserBoardItemTidbitUser = 0x200,
	UserBoardItemTags = 0x400,
	UserPeopleRecentActivity = 0x800
}
