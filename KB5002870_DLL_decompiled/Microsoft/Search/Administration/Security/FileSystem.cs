using System;
using System.IO;
using System.Security.AccessControl;
using Microsoft.Office.Server.Diagnostics;

namespace Microsoft.Search.Administration.Security;

internal class FileSystem : Resources
{
	internal FileSystem(string stringUserProcessGroup, string stringAdminProcessGroup)
		: base(stringUserProcessGroup, stringAdminProcessGroup)
	{
	}

	internal override bool Provision()
	{
		return true;
	}

	internal override void Unprovision()
	{
	}

	internal void EnsureACL(DirectoryInfo directoryInfo, string username)
	{
		if (directoryInfo == null)
		{
			throw new ArgumentNullException("directoryInfo");
		}
		if (string.IsNullOrEmpty(username))
		{
			throw new ArgumentNullException("username");
		}
		DirectorySecurity directorySecurity = directoryInfo.GetAccessControl(AccessControlSections.Access);
		if (!directorySecurity.AreAccessRulesCanonical)
		{
			directorySecurity = new DirectorySecurity();
			ULS.SendTraceTag(1684878709u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "The ACL on '{0}' is not canonical; Clearing non inherited ACEs from the DACL...", directoryInfo.FullName);
		}
		bool modified = false;
		FileSystemAccessRule rule = new FileSystemAccessRule(base.UserProcessGroup, FileSystemRights.FullControl, InheritanceFlags.ContainerInherit | InheritanceFlags.ObjectInherit, PropagationFlags.None, AccessControlType.Allow);
		directorySecurity.ModifyAccessRule(AccessControlModification.Add, rule, out modified);
		ULS.SendTraceTag(1684878710u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "Modifying ACL to allow '{0}' R/W access to '{1}' and to remove access for WSS_WPG...", username, directoryInfo.FullName);
		directoryInfo.SetAccessControl(directorySecurity);
	}
}
