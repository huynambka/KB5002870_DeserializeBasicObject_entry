namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents;

internal enum SqlserverPageSplitOperationState
{
	SPLITEMPTYBTREE = 6,
	SPLITFORDELETE = 2,
	SPLITFORGHOST = 1,
	SPLITFORINSERT = 0,
	SPLITFORINTERNALNODE = 4,
	SPLITFORROOTNODE = 5,
	SPLITFORUPDATE = 3
}
