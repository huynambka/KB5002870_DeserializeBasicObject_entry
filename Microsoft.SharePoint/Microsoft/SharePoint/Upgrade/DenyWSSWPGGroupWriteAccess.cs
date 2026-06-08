using System;
using System.IO;
using System.Security.AccessControl;
using System.Security.Principal;
using Microsoft.SharePoint.Administration;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x020032EF RID: 13039
	[TargetSchemaVersion("16.0.7.6", FromBuild = "16.0.0.0", ToBuild = "17.0.0.0")]
	internal class DenyWSSWPGGroupWriteAccess : SPServerAction
	{
		// Token: 0x17009E88 RID: 40584
		// (get) Token: 0x0601EAF7 RID: 125687 RVA: 0x00A8B478 File Offset: 0x00A89678
		public override string Description
		{
			get
			{
				return "Deny WSS_WPG and IIS_ISURS group write access to the %COMMONPROGRAMFILES%\\Microsoft Shared\\Web Server Extensions\\{14,16}\\TEMPLATE\\LAYOUTS folder";
			}
		}

		// Token: 0x0601EAF8 RID: 125688 RVA: 0x00A8B480 File Offset: 0x00A89680
		public override void Upgrade()
		{
			try
			{
				NTAccount ntaccount = new NTAccount(SPConstants.WorkerProcessGroupName);
				NTAccount ntaccount2 = new NTAccount("IIS_IUSRS");
				FileSystemAccessRule fileSystemAccessRule = new FileSystemAccessRule(ntaccount, FileSystemRights.Write, InheritanceFlags.ContainerInherit | InheritanceFlags.ObjectInherit, PropagationFlags.None, AccessControlType.Deny);
				FileSystemAccessRule fileSystemAccessRule2 = new FileSystemAccessRule(ntaccount2, FileSystemRights.Write, InheritanceFlags.ContainerInherit | InheritanceFlags.ObjectInherit, PropagationFlags.None, AccessControlType.Deny);
				string text = Environment.GetEnvironmentVariable("CommonProgramFiles") ?? Environment.GetFolderPath(Environment.SpecialFolder.CommonProgramFiles);
				foreach (string text2 in new string[] { "14", "16" })
				{
					string text3 = string.Format("%COMMONPROGRAMFILES%\\Microsoft Shared\\Web Server Extensions\\{0}\\TEMPLATE\\LAYOUTS", text2);
					string text4 = Environment.ExpandEnvironmentVariables(text3);
					if (!Directory.Exists(text4))
					{
						text4 = Path.Combine(new string[] { text, "Microsoft Shared", "Web Server Extensions", text2, "TEMPLATE", "LAYOUTS" });
					}
					if (Directory.Exists(text4))
					{
						DirectorySecurity accessControl = Directory.GetAccessControl(text4);
						accessControl.SetAccessRule(fileSystemAccessRule);
						accessControl.SetAccessRule(fileSystemAccessRule2);
						Directory.SetAccessControl(text4, accessControl);
					}
					else
					{
						base.Log.WarningTag(504967247U, "The LAYOUTS folder does not exist at {0}", new object[] { text4 });
					}
				}
			}
			catch (Exception ex)
			{
				base.Log.ErrorTag(504967246U, "Failed denying WSS_WPG and IIS_IUSRS group write access. [Exception={0}]", new object[] { ex.ToString() });
			}
		}
	}
}
