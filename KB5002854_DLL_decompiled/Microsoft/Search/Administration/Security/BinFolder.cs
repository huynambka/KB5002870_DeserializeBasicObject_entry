using System;
using System.IO;
using System.Security.AccessControl;
using System.Security.Principal;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Search.Administration;

namespace Microsoft.Search.Administration.Security;

internal sealed class BinFolder : FileSystem
{
	private static readonly string BIN = "Bin";

	internal BinFolder(string stringUserProcessGroup, string stringAdminProcessGroup)
		: base(stringUserProcessGroup, stringAdminProcessGroup)
	{
	}

	internal void EnsureACL(string username)
	{
		if (string.IsNullOrEmpty(username))
		{
			throw new ArgumentNullException("username");
		}
		string fullName = new DirectoryInfo(SearchAdminUtils.InstallationLocation).FullName;
		string path = Path.Combine(fullName, BIN);
		DirectoryInfo directoryInfo = new DirectoryInfo(path);
		FileSystemAccessRule rule = new FileSystemAccessRule(new NTAccount(username), FileSystemRights.ReadAndExecute, InheritanceFlags.ContainerInherit | InheritanceFlags.ObjectInherit, PropagationFlags.None, AccessControlType.Allow);
		DirectorySecurity accessControl = directoryInfo.GetAccessControl(AccessControlSections.Access);
		accessControl.RemoveAccessRule(rule);
		accessControl.AddAccessRule(rule);
		ULS.SendTraceTag(1684878697u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "Modifying ACL to allow '{0}' R/E access to the BIN folder '{1}'...", username, directoryInfo.FullName);
		directoryInfo.SetAccessControl(accessControl);
	}
}
