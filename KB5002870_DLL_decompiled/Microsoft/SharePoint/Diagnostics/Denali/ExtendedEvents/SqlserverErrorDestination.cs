namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents;

internal enum SqlserverErrorDestination
{
	BUFFER = 16,
	DEFAULT = 1,
	ERRORLOG = 4,
	EVENTLOG = 8,
	FILE = 32,
	NONE = 0,
	USER = 2,
	USERWITHSDSTRANSLATION = 64
}
