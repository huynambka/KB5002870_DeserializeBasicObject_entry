using System;
using System.Collections.Generic;

namespace Microsoft.SharePoint.ApplicationRuntime
{
	// Token: 0x02000FC9 RID: 4041
	internal class DirectoryNode
	{
		// Token: 0x0600A3FB RID: 41979 RVA: 0x0042324B File Offset: 0x0042144B
		protected DirectoryNode(DirectoryNode.StorageType storageType, string path, PathType pathType = PathType.Virtual)
		{
			this.m_storageType = storageType;
			this.m_path = path;
			this.m_pathType = pathType;
		}

		// Token: 0x0600A3FC RID: 41980 RVA: 0x00423268 File Offset: 0x00421468
		internal static bool IsValidPath(string path, PathType pathType, out bool isWildCardMatch)
		{
			if (pathType == PathType.Physical)
			{
				path = DirectoryNode.NormalizePhysicalPath(path);
			}
			isWildCardMatch = false;
			string text;
			string text2;
			DirectoryNode.StorageType storageType;
			bool fileAndDirectoryName = DirectoryNode.GetFileAndDirectoryName(path, pathType, out text, out text2, out storageType);
			if (fileAndDirectoryName)
			{
				isWildCardMatch = DirectoryNode.IsWildCardMatch(text2);
			}
			return fileAndDirectoryName;
		}

		// Token: 0x0600A3FD RID: 41981 RVA: 0x004232A0 File Offset: 0x004214A0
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

		// Token: 0x0600A3FE RID: 41982 RVA: 0x004232E6 File Offset: 0x004214E6
		internal static string ToAbsolute(string virtualPath)
		{
			if (!string.IsNullOrEmpty(virtualPath) && virtualPath.StartsWith("~/"))
			{
				virtualPath = virtualPath.Substring(1);
			}
			return virtualPath;
		}

		// Token: 0x0600A3FF RID: 41983 RVA: 0x00423308 File Offset: 0x00421508
		internal bool AddPath(string path, PathType pathType, bool includeSubFolders, object data)
		{
			if (DirectoryNode.StorageType.Root != this.m_storageType)
			{
				throw new ArgumentException("rootNode");
			}
			bool flag = false;
			string text;
			string text2;
			DirectoryNode.StorageType storageType;
			if (DirectoryNode.GetFileAndDirectoryName(path, pathType, out text, out text2, out storageType))
			{
				DirectoryNode directoryNode = this.FindClosestMatchingNode(storageType, pathType, text);
				if (directoryNode == null)
				{
					return flag;
				}
				DirectoryNode directoryNode2;
				if (directoryNode.Path.Length != text.Length)
				{
					directoryNode2 = directoryNode.CreateChildDirectory(storageType, text, pathType);
					List<DirectoryNode> childNodes = directoryNode.ChildNodes;
					if (childNodes != null)
					{
						for (int i = childNodes.Count - 1; i >= 0; i--)
						{
							DirectoryNode directoryNode3 = childNodes[i];
							if (DirectoryNode.PathStartsWith(directoryNode2, storageType, directoryNode3.Path))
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
				if (DirectoryNode.IsWildCardMatch(text2))
				{
					flag = directoryNode2.AddWildCard(storageType, includeSubFolders, data);
				}
				else
				{
					flag = directoryNode2.AddFile(storageType, text2, data);
				}
			}
			return flag;
		}

		// Token: 0x0600A400 RID: 41984 RVA: 0x00423408 File Offset: 0x00421608
		protected object GetFileData(string path, PathType pathType)
		{
			string text;
			bool flag;
			return this.GetFileData(path, pathType, out text, out flag);
		}

		// Token: 0x0600A401 RID: 41985 RVA: 0x00423424 File Offset: 0x00421624
		protected object GetFileData(string path, PathType pathType, out string matchedDirectoryName, out bool isExactMatched)
		{
			object obj = null;
			isExactMatched = false;
			matchedDirectoryName = string.Empty;
			if (DirectoryNode.StorageType.Root != this.m_storageType)
			{
				throw new ArgumentException("rootNode");
			}
			string text;
			string text2;
			DirectoryNode.StorageType storageType;
			if (DirectoryNode.GetFileAndDirectoryName(path, pathType, out text, out text2, out storageType))
			{
				DirectoryNode directoryNode = this.FindClosestMatchingNode(storageType, pathType, text);
				if (directoryNode != null)
				{
					matchedDirectoryName = directoryNode.Path;
					bool flag = directoryNode.Path.Length == text.Length;
					if (flag)
					{
						Dictionary<string, object> fileListForLocation = directoryNode.GetFileListForLocation(storageType, false);
						if (fileListForLocation != null)
						{
							if (!fileListForLocation.TryGetValue(text2, out obj))
							{
								obj = null;
							}
							else
							{
								isExactMatched = true;
							}
						}
					}
					if (obj == null && directoryNode.WildCardData != null && (directoryNode.IncludeSubFolders || flag))
					{
						obj = directoryNode.WildCardData;
					}
				}
			}
			return obj;
		}

		// Token: 0x0600A402 RID: 41986 RVA: 0x004234D8 File Offset: 0x004216D8
		protected virtual DirectoryNode CreateChildDirectory(DirectoryNode.StorageType storageType, string directoryName, PathType path = PathType.Virtual)
		{
			return new DirectoryNode(storageType, directoryName, path);
		}

		// Token: 0x0600A403 RID: 41987 RVA: 0x004234E2 File Offset: 0x004216E2
		protected virtual object MergeWildCardData(object currentWildCardData, object newWildCardData)
		{
			return null;
		}

		// Token: 0x0600A404 RID: 41988 RVA: 0x004234E5 File Offset: 0x004216E5
		protected virtual object MergeFileData(object currentFileData, object newFileData)
		{
			return null;
		}

		// Token: 0x0600A405 RID: 41989 RVA: 0x004234E8 File Offset: 0x004216E8
		private static bool IsWildCardMatch(string fileName)
		{
			return fileName == "*";
		}

		// Token: 0x0600A406 RID: 41990 RVA: 0x004234F8 File Offset: 0x004216F8
		private static bool GetFileAndDirectoryName(string path, PathType pathType, out string directoryName, out string fileName, out DirectoryNode.StorageType storageType)
		{
			bool flag = false;
			directoryName = null;
			fileName = null;
			storageType = DirectoryNode.StorageType.Unknown;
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
					if (SPRequestModule.IsExcludedPath(path, false))
					{
						storageType = DirectoryNode.StorageType.FileSystem;
					}
					else
					{
						storageType = DirectoryNode.StorageType.Database;
					}
				}
				else
				{
					storageType = DirectoryNode.StorageType.FileSystem;
				}
			}
			return flag;
		}

		// Token: 0x0600A407 RID: 41991 RVA: 0x00423587 File Offset: 0x00421787
		private void SetParent(DirectoryNode parent)
		{
			this.m_parent = parent;
		}

		// Token: 0x0600A408 RID: 41992 RVA: 0x00423590 File Offset: 0x00421790
		private void AddChildNode(DirectoryNode child)
		{
			if (child == null || (child.m_storageType != this.m_storageType && DirectoryNode.StorageType.Root != this.m_storageType))
			{
				throw new ArgumentException("child");
			}
			if (this.m_childNodes == null)
			{
				this.m_childNodes = new List<DirectoryNode>(10);
			}
			this.m_childNodes.Add(child);
		}

		// Token: 0x0600A409 RID: 41993 RVA: 0x004235E3 File Offset: 0x004217E3
		private void RemoveChildNode(DirectoryNode child)
		{
			if (this.m_childNodes == null)
			{
				return;
			}
			this.m_childNodes.Remove(child);
		}

		// Token: 0x0600A40A RID: 41994 RVA: 0x004235FC File Offset: 0x004217FC
		private bool AddWildCard(DirectoryNode.StorageType storageType, bool includeSubFolders, object wildCardData)
		{
			if (storageType != this.m_storageType && DirectoryNode.StorageType.Root != this.m_storageType)
			{
				throw new ArgumentException("storageType");
			}
			bool flag = false;
			if (!this.m_wildCardSet)
			{
				this.m_wildCardData = wildCardData;
				this.m_includeSubFolders = includeSubFolders;
				this.m_wildCardSet = true;
				flag = true;
			}
			else if (this.m_includeSubFolders == includeSubFolders)
			{
				object obj = this.MergeWildCardData(this.m_wildCardData, wildCardData);
				if (obj != null)
				{
					this.m_wildCardData = obj;
					flag = true;
				}
			}
			return flag;
		}

		// Token: 0x0600A40B RID: 41995 RVA: 0x00423670 File Offset: 0x00421870
		private bool AddFile(DirectoryNode.StorageType storageType, string filePath, object data)
		{
			if (storageType != this.m_storageType && DirectoryNode.StorageType.Root != this.m_storageType)
			{
				throw new ArgumentException("storageType");
			}
			bool flag = false;
			Dictionary<string, object> fileListForLocation = this.GetFileListForLocation(storageType, true);
			if (fileListForLocation != null)
			{
				object obj;
				if (fileListForLocation.TryGetValue(filePath, out obj))
				{
					object obj2 = this.MergeFileData(obj, data);
					if (obj2 != null)
					{
						fileListForLocation[filePath] = obj2;
						flag = true;
					}
				}
				else
				{
					fileListForLocation[filePath] = data;
					flag = true;
				}
			}
			return flag;
		}

		// Token: 0x0600A40C RID: 41996 RVA: 0x004236D8 File Offset: 0x004218D8
		private Dictionary<string, object> GetFileListForLocation(DirectoryNode.StorageType storageType, bool create)
		{
			if (storageType != this.m_storageType && DirectoryNode.StorageType.Root != this.m_storageType)
			{
				throw new ArgumentException("storageType");
			}
			Dictionary<string, object> dictionary;
			if (DirectoryNode.StorageType.FileSystem == storageType)
			{
				if (create && this.m_fileSystemFileList == null)
				{
					this.m_fileSystemFileList = new Dictionary<string, object>(StringComparer.OrdinalIgnoreCase);
				}
				dictionary = this.m_fileSystemFileList;
			}
			else
			{
				if (DirectoryNode.StorageType.Database != storageType)
				{
					throw new ArgumentException("storageType");
				}
				if (create && this.m_databaseFileList == null)
				{
					this.m_databaseFileList = new Dictionary<string, object>(DirectoryNode.m_DatabaseStorageTypeStringComparer);
				}
				dictionary = this.m_databaseFileList;
			}
			return dictionary;
		}

		// Token: 0x0600A40D RID: 41997 RVA: 0x00423760 File Offset: 0x00421960
		private DirectoryNode FindClosestMatchingNode(DirectoryNode.StorageType storageType, PathType pathType, string directoryName)
		{
			DirectoryNode directoryNode = null;
			if ((this.m_storageType == storageType && this.m_pathType == pathType) || this.m_storageType == DirectoryNode.StorageType.Root)
			{
				if (directoryName.Length > this.Path.Length && this.ChildNodes != null)
				{
					foreach (DirectoryNode directoryNode2 in this.ChildNodes)
					{
						if (DirectoryNode.PathStartsWith(directoryNode2, storageType, directoryName))
						{
							directoryNode = directoryNode2.FindClosestMatchingNode(storageType, pathType, directoryName);
							break;
						}
					}
				}
				if (directoryNode == null && DirectoryNode.PathStartsWith(this, storageType, directoryName))
				{
					directoryNode = this;
				}
			}
			return directoryNode;
		}

		// Token: 0x0600A40E RID: 41998 RVA: 0x0042380C File Offset: 0x00421A0C
		private static bool PathStartsWith(DirectoryNode directoryNode, DirectoryNode.StorageType storageType, string path)
		{
			bool flag = false;
			string path2 = directoryNode.Path;
			if (storageType == directoryNode.m_storageType || DirectoryNode.StorageType.Root == directoryNode.m_storageType)
			{
				if (storageType == DirectoryNode.StorageType.Database)
				{
					if (DirectoryNode.m_DatabaseStorageTypeStringComparer.Compare(path, 0, path2, 0, path2.Length) == 0)
					{
						flag = true;
					}
				}
				else
				{
					flag = path.StartsWith(path2, StringComparison.OrdinalIgnoreCase);
				}
			}
			return flag;
		}

		// Token: 0x17003203 RID: 12803
		// (get) Token: 0x0600A40F RID: 41999 RVA: 0x0042385C File Offset: 0x00421A5C
		private string Path
		{
			get
			{
				return this.m_path;
			}
		}

		// Token: 0x17003204 RID: 12804
		// (get) Token: 0x0600A410 RID: 42000 RVA: 0x00423864 File Offset: 0x00421A64
		private List<DirectoryNode> ChildNodes
		{
			get
			{
				return this.m_childNodes;
			}
		}

		// Token: 0x17003205 RID: 12805
		// (get) Token: 0x0600A411 RID: 42001 RVA: 0x0042386C File Offset: 0x00421A6C
		private object WildCardData
		{
			get
			{
				return this.m_wildCardData;
			}
		}

		// Token: 0x17003206 RID: 12806
		// (get) Token: 0x0600A412 RID: 42002 RVA: 0x00423874 File Offset: 0x00421A74
		private bool IncludeSubFolders
		{
			get
			{
				return this.m_includeSubFolders;
			}
		}

		// Token: 0x04005E35 RID: 24117
		private string m_path;

		// Token: 0x04005E36 RID: 24118
		private PathType m_pathType;

		// Token: 0x04005E37 RID: 24119
		private DirectoryNode.StorageType m_storageType;

		// Token: 0x04005E38 RID: 24120
		private DirectoryNode m_parent;

		// Token: 0x04005E39 RID: 24121
		private Dictionary<string, object> m_databaseFileList;

		// Token: 0x04005E3A RID: 24122
		private Dictionary<string, object> m_fileSystemFileList;

		// Token: 0x04005E3B RID: 24123
		private List<DirectoryNode> m_childNodes;

		// Token: 0x04005E3C RID: 24124
		private object m_wildCardData;

		// Token: 0x04005E3D RID: 24125
		private bool m_wildCardSet;

		// Token: 0x04005E3E RID: 24126
		private bool m_includeSubFolders;

		// Token: 0x04005E3F RID: 24127
		private static DirectoryNode.DatabaseStorageTypeStringComparer m_DatabaseStorageTypeStringComparer = new DirectoryNode.DatabaseStorageTypeStringComparer();

		// Token: 0x02000FCA RID: 4042
		protected enum StorageType
		{
			// Token: 0x04005E41 RID: 24129
			Unknown,
			// Token: 0x04005E42 RID: 24130
			Root,
			// Token: 0x04005E43 RID: 24131
			Database,
			// Token: 0x04005E44 RID: 24132
			FileSystem
		}

		// Token: 0x02000FCB RID: 4043
		private class DatabaseStorageTypeStringComparer : StringComparer
		{
			// Token: 0x0600A414 RID: 42004 RVA: 0x00423888 File Offset: 0x00421A88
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
							num = this.CompareForSqlNoMatch(strA[i], strB[i]);
							if (num != 0)
							{
								break;
							}
						}
					}
				}
				return num;
			}

			// Token: 0x0600A415 RID: 42005 RVA: 0x004238E5 File Offset: 0x00421AE5
			public override bool Equals(string strA, string strB)
			{
				return this.Compare(strA, strB) == 0;
			}

			// Token: 0x0600A416 RID: 42006 RVA: 0x004238F4 File Offset: 0x00421AF4
			public override int GetHashCode(string obj)
			{
				return StringComparer.OrdinalIgnoreCase.GetHashCode(obj);
			}

			// Token: 0x0600A417 RID: 42007 RVA: 0x00423904 File Offset: 0x00421B04
			internal int Compare(string strA, int indexA, string strB, int indexB, int length)
			{
				int num;
				if ((num = string.Compare(strA, indexA, strB, indexB, length, StringComparison.OrdinalIgnoreCase)) == 0 && strA != strB)
				{
					for (int i = 0; i < length; i++)
					{
						num = this.CompareForSqlNoMatch(strA[indexA + i], strB[indexB + i]);
						if (num != 0)
						{
							break;
						}
					}
				}
				return num;
			}

			// Token: 0x0600A418 RID: 42008 RVA: 0x00423958 File Offset: 0x00421B58
			private int CompareForSqlNoMatch(char a, char b)
			{
				int num = 0;
				if (a <= 'ɖ')
				{
					if (a <= 'Ɖ')
					{
						if (a != 'Ɔ' && a != 'Ɖ')
						{
							return num;
						}
					}
					else
					{
						switch (a)
						{
						case 'Ƒ':
						case 'ƒ':
							break;
						default:
							if (a != 'Ʃ')
							{
								switch (a)
								{
								case 'ɔ':
								case 'ɖ':
									break;
								case 'ɕ':
									return num;
								default:
									return num;
								}
							}
							break;
						}
					}
				}
				else if (a <= 'ѣ')
				{
					if (a != 'ʃ')
					{
						switch (a)
						{
						case 'Ѣ':
						case 'ѣ':
							break;
						default:
							return num;
						}
					}
				}
				else
				{
					switch (a)
					{
					case 'Ҷ':
					case 'ҷ':
						break;
					default:
						if (a != 'Ⅿ' && a != 'ⅿ')
						{
							return num;
						}
						break;
					}
				}
				num = (int)(a - b);
				return num;
			}
		}
	}
}
