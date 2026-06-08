using System;
using System.IO;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration.Backup;

internal sealed class SPRestoreDirectoryDevice : SPBackupDevice
{
	private string m_Directory;

	public override string Location
	{
		get
		{
			return m_Directory;
		}
		set
		{
			m_Directory = ValidateDirectory(value);
		}
	}

	public SPRestoreDirectoryDevice(string directory)
	{
		Location = directory;
	}

	private static string ValidateDirectory(string dir)
	{
		bool flag = false;
		DirectoryInfo directoryInfo = null;
		string text = string.Empty;
		try
		{
			using (SecurityContext.RevertToSelf())
			{
				directoryInfo = new DirectoryInfo(dir);
				if (!directoryInfo.Exists)
				{
					throw new DirectoryNotFoundException(SPResource.GetString("BackupDirNotFound", directoryInfo.FullName, Environment.UserDomainName, Environment.UserName));
				}
				FileInfo[] files = directoryInfo.GetFiles();
				for (int i = 0; i < files.Length; i++)
				{
					if (flag)
					{
						break;
					}
					if (files[i].Name.Equals("spbackup.xml"))
					{
						flag = true;
					}
				}
				if (!flag)
				{
					throw new DirectoryNotFoundException(SPResource.GetString("BackupDirNotFound", dir, Environment.UserDomainName, Environment.UserName));
				}
				string text2 = Path.DirectorySeparatorChar.ToString();
				text = ((!directoryInfo.FullName.EndsWith(text2)) ? text2 : string.Empty);
			}
		}
		catch
		{
			throw;
		}
		return directoryInfo.FullName + text;
	}
}
