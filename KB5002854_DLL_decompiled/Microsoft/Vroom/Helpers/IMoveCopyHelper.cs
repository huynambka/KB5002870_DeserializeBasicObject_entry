using Microsoft.Vroom.Models.Keys;
using Microsoft.Vroom.Wrappers;

namespace Microsoft.Vroom.Helpers;

internal interface IMoveCopyHelper
{
	void Cancel(ISPSite site, MoveCopyJobId moveCopyJobId);

	MoveCopyJobId Copy(ISPListItem sourceItem, DriveKey targetDriveKey, ISPResourcePath targetPath, bool overwrite);

	MoveCopyJobProgress GetProgress(ISPSite site, MoveCopyJobId moveCopyJobId);

	MoveCopyJobId Move(ISPListItem sourceItem, DriveKey targetDriveKey, ISPResourcePath targetPath, bool overwrite);
}
