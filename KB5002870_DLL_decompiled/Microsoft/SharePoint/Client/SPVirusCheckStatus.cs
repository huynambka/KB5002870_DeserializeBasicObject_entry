namespace Microsoft.SharePoint.Client;

public enum SPVirusCheckStatus : byte
{
	Clean,
	Infected,
	InfectedCleanable,
	Cleaned,
	CleanFailed,
	Deleted,
	Timeout
}
