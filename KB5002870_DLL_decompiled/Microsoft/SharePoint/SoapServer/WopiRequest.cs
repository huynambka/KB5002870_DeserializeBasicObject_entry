namespace Microsoft.SharePoint.SoapServer;

internal enum WopiRequest
{
	None,
	CheckFile,
	GetFile,
	PutFile,
	PutRelativeFile,
	CheckFolder,
	GetFolderChildren,
	GetRestrictedLink,
	RevokeRestrictedLink,
	Lock,
	Unlock,
	RefreshLock,
	UnlockAndRelock,
	Cobalt,
	DeleteFile,
	ReadSecureStore,
	RenameFile,
	GetMoreInfo,
	AddActivities,
	CheckUserAccess,
	GetActivities
}
