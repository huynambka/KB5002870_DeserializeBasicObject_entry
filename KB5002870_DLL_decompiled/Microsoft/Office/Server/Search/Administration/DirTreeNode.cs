using System;
using System.Collections;
using System.IO;

namespace Microsoft.Office.Server.Search.Administration;

internal class DirTreeNode
{
	private string m_Name;

	private ArrayList m_Files;

	private ArrayList m_SubDirNodes;

	public bool IsEmpty
	{
		get
		{
			if (m_Name != null)
			{
				if (m_Files == null || m_Files.Count == 0)
				{
					if (m_SubDirNodes != null)
					{
						return 0 == m_SubDirNodes.Count;
					}
					return true;
				}
				return false;
			}
			return true;
		}
	}

	public string Name => m_Name;

	internal static long GetIndexCatalogSize(DirectoryInfo d)
	{
		if (!d.Exists)
		{
			return 0L;
		}
		long num = 0L;
		string[] array = new string[15]
		{
			"*.dir", "*.ci", "*.cix", "*.bsi", "*.bsd", "*.csi", "*.csd", "*.wid", "*.wsb", "index.*",
			"ci*", "SETTINGS.DIA", "DYM_CustomLexicon.bin", "noise*.txt", "ts*.xml"
		};
		string[] array2 = array;
		foreach (string searchPattern in array2)
		{
			FileInfo[] files = d.GetFiles(searchPattern);
			FileInfo[] array3 = files;
			foreach (FileInfo fileInfo in array3)
			{
				try
				{
					num += fileInfo.Length;
				}
				catch (FileNotFoundException)
				{
				}
			}
		}
		DirectoryInfo[] directories = d.GetDirectories();
		DirectoryInfo[] array4 = directories;
		foreach (DirectoryInfo d2 in array4)
		{
			num += GetIndexCatalogSize(d2);
		}
		return num;
	}

	internal long Populate(DirectoryInfo d, long maxlevel)
	{
		if (0 == maxlevel)
		{
			throw new Exception("Directory hierarchy is too deep");
		}
		if (!d.Exists)
		{
			return 0L;
		}
		m_Name = d.Name;
		long num = 0L;
		FileInfo[] files = d.GetFiles();
		FileInfo[] array = files;
		foreach (FileInfo fileInfo in array)
		{
			if (IsNeedCopy(fileInfo))
			{
				if (m_Files == null)
				{
					m_Files = new ArrayList();
				}
				m_Files.Add(fileInfo.FullName);
				num += fileInfo.Length;
			}
		}
		DirectoryInfo[] directories = d.GetDirectories();
		DirectoryInfo[] array2 = directories;
		foreach (DirectoryInfo d2 in array2)
		{
			if (m_SubDirNodes == null)
			{
				m_SubDirNodes = new ArrayList();
			}
			DirTreeNode dirTreeNode = new DirTreeNode();
			num += dirTreeNode.Populate(d2, maxlevel - 1);
			if (!dirTreeNode.IsEmpty)
			{
				m_SubDirNodes.Add(dirTreeNode);
			}
		}
		return num;
	}

	public bool IsNeedCopy(FileInfo fi)
	{
		return true;
	}

	public void CopyTo(string dst, bool bCleanupDestination)
	{
		CopyTo(dst, bCleanupDestination, null);
	}

	public void CopyTo(string dst, bool bCleanupDestination, FileCopyProgressIndicator progress)
	{
		DirectoryInfo directoryInfo = new DirectoryInfo(dst);
		if (directoryInfo.Exists && bCleanupDestination)
		{
			directoryInfo.Delete(recursive: true);
		}
		DirectoryInfo dst2 = new DirectoryInfo(dst);
		FileCopier fcopier = new FileCopier(progress);
		CopyTo(dst2, ref fcopier);
		fcopier.Finish();
	}

	public void CopyTo(DirectoryInfo dst, ref FileCopier fcopier)
	{
		if (IsEmpty)
		{
			return;
		}
		if (!dst.Exists)
		{
			dst.Create();
		}
		if (m_Files != null)
		{
			foreach (string file in m_Files)
			{
				string dstPath = Path.Combine(dst.FullName, Path.GetFileName(file));
				fcopier.Copy(file, dstPath);
			}
		}
		if (m_SubDirNodes == null)
		{
			return;
		}
		foreach (DirTreeNode subDirNode in m_SubDirNodes)
		{
			DirectoryInfo dst2 = new DirectoryInfo(Path.Combine(dst.FullName, subDirNode.Name));
			subDirNode.CopyTo(dst2, ref fcopier);
		}
	}
}
