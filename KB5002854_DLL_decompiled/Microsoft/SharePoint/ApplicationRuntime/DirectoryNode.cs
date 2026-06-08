using System;
using System.Collections.Generic;

namespace Microsoft.SharePoint.ApplicationRuntime;

internal class DirectoryNode
{
	protected enum StorageType
	{
		Unknown,
		Root,
		Database,
		FileSystem
	}

	private class DatabaseStorageTypeStringComparer : StringComparer
	{
		public override int Compare(string strA, string strB)
		{
			int num;
			if ((num = string.Compare(strA, strB, StringComparison.OrdinalIgnoreCase)) == 0 && strA != strB)
			{
				num = strA.Length - strB.Length;
				if (num == 0)
				{
					for (int i = 0; i < strA.Length; i++)
					{
						num = CompareForSqlNoMatch(strA[i], strB[i]);
						if (num != 0)
						{
							break;
						}
					}
				}
			}
			return num;
		}

		public override bool Equals(string strA, string strB)
		{
			if (Compare(strA, strB) != 0)
			{
				return false;
			}
			return true;
		}

		public override int GetHashCode(string obj)
		{
			return StringComparer.OrdinalIgnoreCase.GetHashCode(obj);
		}

		internal int Compare(string strA, int indexA, string strB, int indexB, int length)
		{
			int num = 0;
			if ((num = string.Compare(strA, indexA, strB, indexB, length, StringComparison.OrdinalIgnoreCase)) == 0 && strA != strB)
			{
				for (int i = 0; i < length; i++)
				{
					num = CompareForSqlNoMatch(strA[indexA + i], strB[indexB + i]);
					if (num != 0)
					{
						break;
					}
				}
			}
			return num;
		}

		private int CompareForSqlNoMatch(char a, char b)
		{
			int result = 0;
			switch (a)
			{
			case 390:
			case 393:
			case 401:
			case 402:
			case 425:
			case 596:
			case 598:
			case 643:
			case 1122:
			case 1123:
			case 1206:
			case 1207:
			case 8559:
			case 8575:
				result = a - b;
				break;
			}
			return result;
		}
	}

	private string m_path;

	private PathType m_pathType;

	private StorageType m_storageType;

	private DirectoryNode m_parent;

	private Dictionary<string, object> m_databaseFileList;

	private Dictionary<string, object> m_fileSystemFileList;

	private List<DirectoryNode> m_childNodes;

	private object m_wildCardData;

	private bool m_wildCardSet;

	private bool m_includeSubFolders;

	private static DatabaseStorageTypeStringComparer m_DatabaseStorageTypeStringComparer = new DatabaseStorageTypeStringComparer();

	private string Path => m_path;

	private List<DirectoryNode> ChildNodes => m_childNodes;

	private object WildCardData => m_wildCardData;

	private bool IncludeSubFolders => m_includeSubFolders;

	protected DirectoryNode(StorageType storageType, string path, PathType pathType = PathType.Virtual)
	{
		m_storageType = storageType;
		m_path = path;
		m_pathType = pathType;
	}

	internal static bool IsValidPath(string path, PathType pathType, out bool isWildCardMatch)
	{
		if (pathType == PathType.Physical)
		{
			path = NormalizePhysicalPath(path);
		}
		isWildCardMatch = false;
		bool flag = false;
		flag = GetFileAndDirectoryName(path, pathType, out var _, out var fileName, out var _);
		if (flag)
		{
			isWildCardMatch = IsWildCardMatch(fileName);
		}
		return flag;
	}

	internal static string NormalizePhysicalPath(string physicalPath)
	{
		string text = string.Empty;
		if (!string.IsNullOrEmpty(physicalPath))
		{
			text = physicalPath.Replace("\\", "/");
			if (!text.StartsWith("/"))
			{
				text = "/" + text;
			}
		}
		return text;
	}

	internal static string ToAbsolute(string virtualPath)
	{
		if (!string.IsNullOrEmpty(virtualPath) && virtualPath.StartsWith("~/"))
		{
			virtualPath = virtualPath.Substring(1);
		}
		return virtualPath;
	}

	internal bool AddPath(string path, PathType pathType, bool includeSubFolders, object data)
	{
		if (StorageType.Root != m_storageType)
		{
			throw new ArgumentException("rootNode");
		}
		bool result = false;
		if (GetFileAndDirectoryName(path, pathType, out var directoryName, out var fileName, out var storageType))
		{
			DirectoryNode directoryNode = FindClosestMatchingNode(storageType, pathType, directoryName);
			if (directoryNode == null)
			{
				return result;
			}
			DirectoryNode directoryNode2 = null;
			if (directoryNode.Path.Length != directoryName.Length)
			{
				directoryNode2 = directoryNode.CreateChildDirectory(storageType, directoryName, pathType);
				List<DirectoryNode> childNodes = directoryNode.ChildNodes;
				if (childNodes != null)
				{
					for (int num = childNodes.Count - 1; num >= 0; num--)
					{
						DirectoryNode directoryNode3 = childNodes[num];
						if (PathStartsWith(directoryNode2, storageType, directoryNode3.Path))
						{
							directoryNode.RemoveChildNode(directoryNode3);
							directoryNode3.SetParent(directoryNode2);
							directoryNode2.AddChildNode(directoryNode3);
						}
					}
				}
				directoryNode2.SetParent(directoryNode);
				directoryNode.AddChildNode(directoryNode2);
			}
			else
			{
				directoryNode2 = directoryNode;
			}
			result = ((!IsWildCardMatch(fileName)) ? directoryNode2.AddFile(storageType, fileName, data) : directoryNode2.AddWildCard(storageType, includeSubFolders, data));
		}
		return result;
	}

	protected object GetFileData(string path, PathType pathType)
	{
		string matchedDirectoryName;
		bool isExactMatched;
		return GetFileData(path, pathType, out matchedDirectoryName, out isExactMatched);
	}

	protected object GetFileData(string path, PathType pathType, out string matchedDirectoryName, out bool isExactMatched)
	{
		object value = null;
		isExactMatched = false;
		matchedDirectoryName = string.Empty;
		if (StorageType.Root != m_storageType)
		{
			throw new ArgumentException("rootNode");
		}
		if (GetFileAndDirectoryName(path, pathType, out var directoryName, out var fileName, out var storageType))
		{
			DirectoryNode directoryNode = FindClosestMatchingNode(storageType, pathType, directoryName);
			if (directoryNode != null)
			{
				matchedDirectoryName = directoryNode.Path;
				bool flag = directoryNode.Path.Length == directoryName.Length;
				if (flag)
				{
					Dictionary<string, object> fileListForLocation = directoryNode.GetFileListForLocation(storageType, create: false);
					if (fileListForLocation != null)
					{
						if (!fileListForLocation.TryGetValue(fileName, out value))
						{
							value = null;
						}
						else
						{
							isExactMatched = true;
						}
					}
				}
				if (value == null && directoryNode.WildCardData != null && (directoryNode.IncludeSubFolders || flag))
				{
					value = directoryNode.WildCardData;
				}
			}
		}
		return value;
	}

	protected virtual DirectoryNode CreateChildDirectory(StorageType storageType, string directoryName, PathType path = PathType.Virtual)
	{
		return new DirectoryNode(storageType, directoryName, path);
	}

	protected virtual object MergeWildCardData(object currentWildCardData, object newWildCardData)
	{
		return null;
	}

	protected virtual object MergeFileData(object currentFileData, object newFileData)
	{
		return null;
	}

	private static bool IsWildCardMatch(string fileName)
	{
		return fileName == "*";
	}

	private static bool GetFileAndDirectoryName(string path, PathType pathType, out string directoryName, out string fileName, out StorageType storageType)
	{
		bool flag = false;
		directoryName = null;
		fileName = null;
		storageType = StorageType.Unknown;
		if (path != null)
		{
			path = path.Trim();
		}
		if (!string.IsNullOrEmpty(path) && path.Length > 1 && path[0] == '/' && !path.EndsWith("/"))
		{
			int num = path.LastIndexOf('/');
			directoryName = path.Substring(0, num + 1);
			fileName = path.Substring(num + 1);
			flag = true;
		}
		if (flag)
		{
			if (pathType == PathType.Virtual)
			{
				if (SPRequestModule.IsExcludedPath(path))
				{
					storageType = StorageType.FileSystem;
				}
				else
				{
					storageType = StorageType.Database;
				}
			}
			else
			{
				storageType = StorageType.FileSystem;
			}
		}
		return flag;
	}

	private void SetParent(DirectoryNode parent)
	{
		m_parent = parent;
	}

	private void AddChildNode(DirectoryNode child)
	{
		if (child == null || (child.m_storageType != m_storageType && StorageType.Root != m_storageType))
		{
			throw new ArgumentException("child");
		}
		if (m_childNodes == null)
		{
			m_childNodes = new List<DirectoryNode>(10);
		}
		m_childNodes.Add(child);
	}

	private void RemoveChildNode(DirectoryNode child)
	{
		if (m_childNodes != null)
		{
			m_childNodes.Remove(child);
		}
	}

	private bool AddWildCard(StorageType storageType, bool includeSubFolders, object wildCardData)
	{
		if (storageType != m_storageType && StorageType.Root != m_storageType)
		{
			throw new ArgumentException("storageType");
		}
		bool result = false;
		if (!m_wildCardSet)
		{
			m_wildCardData = wildCardData;
			m_includeSubFolders = includeSubFolders;
			m_wildCardSet = true;
			result = true;
		}
		else if (m_includeSubFolders == includeSubFolders)
		{
			object obj = MergeWildCardData(m_wildCardData, wildCardData);
			if (obj != null)
			{
				m_wildCardData = obj;
				result = true;
			}
		}
		return result;
	}

	private bool AddFile(StorageType storageType, string filePath, object data)
	{
		if (storageType != m_storageType && StorageType.Root != m_storageType)
		{
			throw new ArgumentException("storageType");
		}
		bool result = false;
		Dictionary<string, object> fileListForLocation = GetFileListForLocation(storageType, create: true);
		if (fileListForLocation != null)
		{
			if (fileListForLocation.TryGetValue(filePath, out var value))
			{
				object obj = MergeFileData(value, data);
				if (obj != null)
				{
					fileListForLocation[filePath] = obj;
					result = true;
				}
			}
			else
			{
				fileListForLocation[filePath] = data;
				result = true;
			}
		}
		return result;
	}

	private Dictionary<string, object> GetFileListForLocation(StorageType storageType, bool create)
	{
		Dictionary<string, object> dictionary = null;
		if (storageType != m_storageType && StorageType.Root != m_storageType)
		{
			throw new ArgumentException("storageType");
		}
		if (StorageType.FileSystem == storageType)
		{
			if (create && m_fileSystemFileList == null)
			{
				m_fileSystemFileList = new Dictionary<string, object>(StringComparer.OrdinalIgnoreCase);
			}
			return m_fileSystemFileList;
		}
		if (StorageType.Database == storageType)
		{
			if (create && m_databaseFileList == null)
			{
				m_databaseFileList = new Dictionary<string, object>(m_DatabaseStorageTypeStringComparer);
			}
			return m_databaseFileList;
		}
		throw new ArgumentException("storageType");
	}

	private DirectoryNode FindClosestMatchingNode(StorageType storageType, PathType pathType, string directoryName)
	{
		DirectoryNode directoryNode = null;
		if ((m_storageType == storageType && m_pathType == pathType) || m_storageType == StorageType.Root)
		{
			if (directoryName.Length > Path.Length && ChildNodes != null)
			{
				foreach (DirectoryNode childNode in ChildNodes)
				{
					if (PathStartsWith(childNode, storageType, directoryName))
					{
						directoryNode = childNode.FindClosestMatchingNode(storageType, pathType, directoryName);
						break;
					}
				}
			}
			if (directoryNode == null && PathStartsWith(this, storageType, directoryName))
			{
				directoryNode = this;
			}
		}
		return directoryNode;
	}

	private static bool PathStartsWith(DirectoryNode directoryNode, StorageType storageType, string path)
	{
		bool result = false;
		string path2 = directoryNode.Path;
		if (storageType == directoryNode.m_storageType || StorageType.Root == directoryNode.m_storageType)
		{
			if (storageType == StorageType.Database)
			{
				if (m_DatabaseStorageTypeStringComparer.Compare(path, 0, path2, 0, path2.Length) == 0)
				{
					result = true;
				}
			}
			else
			{
				result = path.StartsWith(path2, StringComparison.OrdinalIgnoreCase);
			}
		}
		return result;
	}
}
