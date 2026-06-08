using System;
using System.IO;
using System.Security.AccessControl;
using System.Security.Principal;
using Microsoft.SharePoint.Administration;

namespace Microsoft.SharePoint.Upgrade;

[TargetSchemaVersion("16.0.7.7", FromBuild = "16.0.0.0", ToBuild = "17.0.0.0")]
internal class UnsetDenyWSSWPGGroupWriteAccess : SPServerAction
{
	public override string Description => "Unset deny WSS_WPG and IIS_IUSRS groups write access to the %COMMONPROGRAMFILES%\\Microsoft Shared\\Web Server Extensions\\{14,16}\\TEMPLATE\\LAYOUTS folder";

	public override void Upgrade()
	{
		try
		{
			NTAccount identity = new NTAccount(SPConstants.WorkerProcessGroupName);
			NTAccount identity2 = new NTAccount("IIS_IUSRS");
			FileSystemAccessRule rule = new FileSystemAccessRule(identity, FileSystemRights.Write, InheritanceFlags.ContainerInherit | InheritanceFlags.ObjectInherit, PropagationFlags.None, AccessControlType.Deny);
			FileSystemAccessRule rule2 = new FileSystemAccessRule(identity2, FileSystemRights.Write, InheritanceFlags.ContainerInherit | InheritanceFlags.ObjectInherit, PropagationFlags.None, AccessControlType.Deny);
			string text = Environment.GetEnvironmentVariable("CommonProgramFiles") ?? Environment.GetFolderPath(Environment.SpecialFolder.CommonProgramFiles);
			string[] array = new string[2] { "14", "16" };
			foreach (string text2 in array)
			{
				string name = $"%COMMONPROGRAMFILES%\\Microsoft Shared\\Web Server Extensions\\{text2}\\TEMPLATE\\LAYOUTS";
				string text3 = Environment.ExpandEnvironmentVariables(name);
				if (!Directory.Exists(text3))
				{
					text3 = Path.Combine(text, "Microsoft Shared", "Web Server Extensions", text2, "TEMPLATE", "LAYOUTS");
				}
				if (Directory.Exists(text3))
				{
					DirectorySecurity accessControl = Directory.GetAccessControl(text3);
					accessControl.RemoveAccessRuleSpecific(rule);
					accessControl.RemoveAccessRuleSpecific(rule2);
					Directory.SetAccessControl(text3, accessControl);
				}
				else
				{
					base.Log.WarningTag(504698074u, "The LAYOUTS folder does not exist at {0}", text3);
				}
			}
		}
		catch (Exception ex)
		{
			base.Log.ErrorTag(504698073u, "Failed unsetting deny WSS_WPG and IIS_IUSRS group write access. [Exception={0}]", ex.ToString());
		}
	}
}
