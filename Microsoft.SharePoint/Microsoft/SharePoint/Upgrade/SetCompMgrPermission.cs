using System;
using System.IO;
using System.Security.AccessControl;
using System.Security.Principal;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x020032E9 RID: 13033
	[TargetSchemaVersion("16.0.6.0")]
	internal class SetCompMgrPermission : SPServerAction
	{
		// Token: 0x17009E82 RID: 40578
		// (get) Token: 0x0601EAE3 RID: 125667 RVA: 0x00A8AF4A File Offset: 0x00A8914A
		public override string Description
		{
			get
			{
				return "Make CompMgr folder hierarchy writable for local services.";
			}
		}

		// Token: 0x0601EAE4 RID: 125668 RVA: 0x00A8AF54 File Offset: 0x00A89154
		public override void Upgrade()
		{
			string rootSetupPath = SPUtility.GetRootSetupPath(SPWebApplication.COMPMGR_PATH);
			DirectoryInfo directoryInfo = SPServer.CreateDirectory(rootSetupPath, SPAclGroupAccessLevel.AppBinFolder);
			SPServer.ResetAcl(directoryInfo, SPAclGroupAccessLevel.WSSWPG_Full, true);
			SPServer.GivePermissions(directoryInfo, WellKnownSidType.LocalServiceSid, FileSystemRights.Modify);
		}
	}
}
