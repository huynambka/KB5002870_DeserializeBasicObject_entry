namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents;

internal enum FilestreamFiletableNsoCpCommand
{
	EnumerateDirectory = 10,
	Fsctl = 7,
	GetLogicalFileName = 14,
	GetPhysicalFileName = 15,
	Last = 17,
	None = 0,
	PostCleanup = 4,
	PostClose = 6,
	PostCreate = 2,
	PreCleanup = 3,
	PreClose = 5,
	PreCreate = 1,
	QueryFSInfo = 13,
	QueryInfo = 8,
	QuerySecurity = 11,
	SetInfo = 9,
	SetSecurity = 12,
	WriteCompletion = 16
}
