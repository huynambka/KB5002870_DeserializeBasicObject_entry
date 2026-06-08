using System;
using System.IO;

namespace Microsoft.Search.Administration.Security;

internal sealed class TasksFolder : FileSystem
{
	private static readonly string TASKS = "Tasks";

	internal TasksFolder(string stringUserProcessGroup, string stringAdminProcessGroup)
		: base(stringUserProcessGroup, stringAdminProcessGroup)
	{
	}

	internal void EnsureACL(string username)
	{
		string fullName = new DirectoryInfo(Environment.SystemDirectory).Parent.FullName;
		string path = Path.Combine(fullName, TASKS);
		DirectoryInfo directoryInfo = new DirectoryInfo(path);
		EnsureACL(directoryInfo, username);
	}
}
