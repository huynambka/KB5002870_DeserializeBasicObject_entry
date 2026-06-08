using System.IO;
using System.Security.AccessControl;
using System.Security.Principal;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Upgrade;

[TargetSchemaVersion("16.0.6.0")]
internal class SetCompMgrPermission : SPServerAction
{
	public override string Description => "Make CompMgr folder hierarchy writable for local services.";

	public override void Upgrade()
	{
		string rootSetupPath = Microsoft.SharePoint.Utilities.SPUtility.GetRootSetupPath(SPWebApplication.COMPMGR_PATH);
		DirectoryInfo directoryInfo = SPServer.CreateDirectory(rootSetupPath, SPAclGroupAccessLevel.AppBinFolder);
		SPServer.ResetAcl(directoryInfo, SPAclGroupAccessLevel.WSSWPG_Full, append: true);
		SPServer.GivePermissions(directoryInfo, WellKnownSidType.LocalServiceSid, FileSystemRights.Modify);
	}
}
