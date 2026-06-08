using System;
using System.Collections.Generic;
using System.IO;
using System.Security.AccessControl;
using System.Security.Principal;
using System.Text;

namespace Microsoft.Office.Web.Common.Util;

public static class FileUtil
{
	private static char[] invalidChars = new char[5] { '/', '\\', ':', '*', '?' };

	public static string CreateUniqueTempDir(string namePrefix)
	{
		string text = string.Empty;
		int num = 10;
		StringBuilder stringBuilder = new StringBuilder();
		string tempPath = Path.GetTempPath();
		while (num > 0 && string.IsNullOrEmpty(text))
		{
			Guid guid = Guid.NewGuid();
			stringBuilder.Length = 0;
			stringBuilder.Append(tempPath);
			stringBuilder.Append(namePrefix);
			stringBuilder.Append(guid.ToString());
			text = stringBuilder.ToString();
			if (!Directory.Exists(text))
			{
				try
				{
					Directory.CreateDirectory(stringBuilder.ToString());
				}
				catch (IOException ex)
				{
					Log.TraceTag(6112483u, (LogCategory)385, Log.Level.Warning, "Unable to create a unique temporary directory {0}: {1}", text, ex);
					text = string.Empty;
				}
			}
			else
			{
				text = string.Empty;
			}
			num = checked(num - 1);
		}
		return text;
	}

	public static int CopyStream(Stream srcStream, Stream destStream)
	{
		if (srcStream == null || destStream == null)
		{
			throw new ArgumentNullException();
		}
		byte[] array = new byte[65536];
		int num = 0;
		int num2 = 0;
		while ((num = srcStream.Read(array, 0, array.Length)) > 0)
		{
			destStream.Write(array, 0, num);
			num2 = checked(num2 + num);
		}
		return num2;
	}

	public static DirectorySecurity CreateNonInheritDirectorySecurity()
	{
		DirectorySecurity directorySecurity = new DirectorySecurity();
		SecurityIdentifier identityReference = new SecurityIdentifier(WellKnownSidType.BuiltinAdministratorsSid, null);
		FileSystemAccessRule rule = (FileSystemAccessRule)directorySecurity.AccessRuleFactory(identityReference, 2032127, isInherited: false, InheritanceFlags.ContainerInherit | InheritanceFlags.ObjectInherit, PropagationFlags.None, AccessControlType.Allow);
		SecurityIdentifier identityReference2 = new SecurityIdentifier(WellKnownSidType.CreatorOwnerSid, null);
		FileSystemAccessRule rule2 = (FileSystemAccessRule)directorySecurity.AccessRuleFactory(identityReference2, 2032127, isInherited: false, InheritanceFlags.ContainerInherit | InheritanceFlags.ObjectInherit, PropagationFlags.None, AccessControlType.Allow);
		SecurityIdentifier user = WindowsIdentity.GetCurrent().User;
		FileSystemAccessRule rule3 = (FileSystemAccessRule)directorySecurity.AccessRuleFactory(user, 2032127, isInherited: false, InheritanceFlags.ContainerInherit | InheritanceFlags.ObjectInherit, PropagationFlags.None, AccessControlType.Allow);
		directorySecurity.ResetAccessRule(rule);
		directorySecurity.AddAccessRule(rule2);
		directorySecurity.AddAccessRule(rule3);
		directorySecurity.SetAccessRuleProtection(isProtected: true, preserveInheritance: false);
		return directorySecurity;
	}

	public static void CreateDir(string dirName)
	{
		Directory.CreateDirectory(dirName);
		DirectorySecurity accessControl = CreateNonInheritDirectorySecurity();
		new DirectoryInfo(dirName).SetAccessControl(accessControl);
	}

	public static void GiveFullPermissions(string dirName, string sid)
	{
		FileSystemRights fileSystemRights = FileSystemRights.ReadAndExecute | FileSystemRights.ChangePermissions | FileSystemRights.TakeOwnership;
		DirectorySecurity directorySecurity = new DirectorySecurity();
		SecurityIdentifier identityReference = new SecurityIdentifier(sid);
		checked
		{
			_ = (int)(0x1F01FFu & ~(uint)fileSystemRights);
			FileSystemAccessRule rule = (FileSystemAccessRule)directorySecurity.AccessRuleFactory(identityReference, 2032127, isInherited: false, InheritanceFlags.ContainerInherit | InheritanceFlags.ObjectInherit, PropagationFlags.None, AccessControlType.Allow);
			directorySecurity.AddAccessRule(rule);
			directorySecurity.SetAccessRuleProtection(isProtected: false, preserveInheritance: true);
			new DirectoryInfo(dirName).SetAccessControl(directorySecurity);
		}
	}

	public static List<string> GetFilesRecursivelyInDirectory(string directory)
	{
		if (!Directory.Exists(directory))
		{
			Log.TraceTag(1668101241u, (LogCategory)385, Log.Level.Info, "directory {0} does not exist", directory);
			return new List<string>();
		}
		List<string> list = new List<string>();
		Queue<string> queue = new Queue<string>();
		queue.Enqueue(directory);
		try
		{
			while (queue.Count > 0)
			{
				directory = queue.Dequeue();
				list.AddRange(Directory.GetFiles(directory));
				string[] directories = Directory.GetDirectories(directory);
				foreach (string item in directories)
				{
					queue.Enqueue(item);
				}
			}
		}
		catch (IOException ex)
		{
			Log.TraceTag(1668101242u, (LogCategory)385, Log.Level.Warning, "Excetion while enumerating directory {0}: {1}", directory, ex.ToString());
		}
		return list;
	}

	public static void DeleteAllDirectoriesMatchingSubstring(string parentDirectory, string pattern)
	{
		string[] array = null;
		try
		{
			array = Directory.GetDirectories(parentDirectory, pattern);
		}
		catch (IOException ex)
		{
			Log.TraceTag(1630627450u, (LogCategory)385, Log.Level.Info, "Exception while enumerating application worker temporary directories. Directory: {0}, pattern: {1}, Exception: {2}", parentDirectory, pattern, ex.ToString());
		}
		catch (UnauthorizedAccessException ex2)
		{
			Log.TraceTag(1630627632u, (LogCategory)385, Log.Level.Info, "Exception while enumerating application worker temporary directories. Directory: {0}, pattern: {1}, Exception: {2}", parentDirectory, pattern, ex2.ToString());
		}
		if (array == null || array.Length == 0)
		{
			Log.TraceTag(1630627633u, (LogCategory)385, Log.Level.Verbose, "No application worker temporary directories to delete");
			return;
		}
		string[] array2 = array;
		foreach (string text in array2)
		{
			try
			{
				Directory.Delete(text, recursive: true);
			}
			catch (IOException ex3)
			{
				Log.TraceTag(1630627634u, (LogCategory)385, Log.Level.Info, "Exception while deleting application worker temporary directory:{0} Exception: {1}", text, ex3.ToString());
			}
			catch (UnauthorizedAccessException ex4)
			{
				Log.TraceTag(1630627635u, (LogCategory)385, Log.Level.Info, "Exception while deleting application worker temporary directory:{0} Exception: {1}", text, ex4.ToString());
			}
		}
	}

	public static bool IsValidFileName(string fileName)
	{
		if (string.IsNullOrEmpty(fileName))
		{
			return false;
		}
		if (fileName.Contains(".."))
		{
			return false;
		}
		if (fileName.IndexOfAny(invalidChars) != -1)
		{
			return false;
		}
		if (fileName.IndexOfAny(Path.GetInvalidFileNameChars()) != -1)
		{
			return false;
		}
		if (fileName.IndexOfAny(Path.GetInvalidPathChars()) != -1)
		{
			return false;
		}
		if (fileName.Length > 1024)
		{
			return false;
		}
		return true;
	}

	public static bool IsValidFileName(string directory, string fileName)
	{
		if (string.IsNullOrEmpty(directory))
		{
			return false;
		}
		return IsValidFileName(fileName);
	}

	public static string StripFileExtension(string fileName)
	{
		int num = fileName.LastIndexOf('.');
		if (num >= 0)
		{
			return fileName.Substring(0, num);
		}
		return fileName;
	}
}
