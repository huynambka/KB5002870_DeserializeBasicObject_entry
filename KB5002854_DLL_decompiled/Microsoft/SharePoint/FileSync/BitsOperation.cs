namespace Microsoft.SharePoint.FileSync;

internal enum BitsOperation
{
	NotSet,
	CreateSession,
	CloseSession,
	CancelSession,
	Ack,
	Fragment,
	Ping,
	EnsureSession,
	QuerySession
}
