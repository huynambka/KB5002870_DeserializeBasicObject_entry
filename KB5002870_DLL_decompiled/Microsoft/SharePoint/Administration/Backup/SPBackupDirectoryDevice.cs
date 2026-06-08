using System.IO;
using System.Runtime.CompilerServices;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration.Backup;

internal sealed class SPBackupDirectoryDevice : SPBackupDevice
{
	private string m_Directory;

	private SPDirectoryNameGenerator m_DirGenerator;

	public override string Location
	{
		get
		{
			return m_Directory;
		}
		set
		{
			m_Directory = ValidateDirectory(value, m_DirGenerator);
		}
	}

	internal string CurrentDirectoryName => m_DirGenerator.CurrentDirectoryName;

	internal ushort CurrentDirectoryNumber => m_DirGenerator.CurrentDirectoryNumber;

	public SPBackupDirectoryDevice(string directory)
		: this(directory, 0)
	{
	}

	internal SPBackupDirectoryDevice(string directory, ushort startDir)
	{
		m_DirGenerator = new SPDirectoryNameGenerator(startDir);
		Location = directory;
	}

	[MethodImpl(MethodImplOptions.Synchronized)]
	private static string ValidateDirectory(string dir, SPDirectoryNameGenerator dirGen)
	{
		string empty = string.Empty;
		try
		{
			using (SecurityContext.RevertToSelf())
			{
				DirectoryInfo directoryInfo = new DirectoryInfo(dir);
				if (!directoryInfo.Exists)
				{
					CreateDirectoryAsProcessAccount(directoryInfo.FullName);
				}
				empty = directoryInfo.FullName + Path.DirectorySeparatorChar;
				bool flag = false;
				while (!flag)
				{
					string text = dirGen.NextDirectoryName();
					DirectoryInfo directoryInfo2 = new DirectoryInfo(empty + text);
					if (!directoryInfo2.Exists)
					{
						CreateDirectoryAsProcessAccount(directoryInfo2.FullName);
						empty = directoryInfo2.FullName + Path.DirectorySeparatorChar;
						flag = true;
					}
				}
				return empty;
			}
		}
		catch
		{
			throw;
		}
	}

	internal static void CreateDirectoryAsProcessAccount(string strDir)
	{
		try
		{
			using (SecurityContext.RevertToSelf())
			{
				DirectoryInfo directoryInfo = new DirectoryInfo(strDir);
				if (!directoryInfo.Exists)
				{
					directoryInfo.Create();
				}
				directoryInfo.Refresh();
				if (!directoryInfo.Exists)
				{
					throw new DirectoryNotFoundException();
				}
			}
		}
		catch
		{
			throw;
		}
	}
}
