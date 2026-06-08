using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint;

[ClientCallableType]
internal enum SpecialFolderType
{
	Attachment,
	Photos,
	CameraRoll,
	Music,
	Apps,
	AppRoot,
	Desktop,
	Documents,
	ScreenShots,
	Templates
}
