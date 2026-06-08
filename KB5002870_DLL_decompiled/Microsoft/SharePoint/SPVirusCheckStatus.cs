using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint;

[ClientCallableType]
[SubsetCallableType]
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
