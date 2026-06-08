namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents;

internal enum SqlserverRpcRequestType
{
	Delete = 12,
	FetchNextRow = 1,
	FetchNextRowWithSetRange = 2,
	FetchRowByKeyValue = 3,
	InsertRow = 4,
	InsertRowMarker = 6,
	InsertRowSpecial = 5,
	InsertRowSpecialMarker = 7,
	LobAction = 16,
	LobActionByKey = 18,
	LobActionByMarker = 17,
	LobFetchSpecial = 19,
	LobFetchSpecialByKey = 20,
	LocateAndDeleteRow = 13,
	LocateAndUpdateRow = 14,
	LocateOrInsertRow = 15,
	Max = 21,
	Nil = 0,
	PrepareToDelete = 10,
	PrepareToDeleteOpt = 11,
	SetData = 8,
	SetDataSpecial = 9
}
