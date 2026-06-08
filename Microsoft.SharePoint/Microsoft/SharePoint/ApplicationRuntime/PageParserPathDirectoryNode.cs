using System;

namespace Microsoft.SharePoint.ApplicationRuntime
{
	// Token: 0x02000FCD RID: 4045
	internal class PageParserPathDirectoryNode : DirectoryNode
	{
		// Token: 0x0600A422 RID: 42018 RVA: 0x00423AF4 File Offset: 0x00421CF4
		private PageParserPathDirectoryNode(DirectoryNode.StorageType storageType, string path, PathType pathType = PathType.Virtual)
			: base(storageType, path, pathType)
		{
		}

		// Token: 0x0600A423 RID: 42019 RVA: 0x00423AFF File Offset: 0x00421CFF
		internal static PageParserPathDirectoryNode CreateRootNode()
		{
			return new PageParserPathDirectoryNode(DirectoryNode.StorageType.Root, "/", PathType.Virtual);
		}

		// Token: 0x0600A424 RID: 42020 RVA: 0x00423B10 File Offset: 0x00421D10
		internal PageParserSettings GetPageParserSettings(string virtualPath, string physicalPath = "")
		{
			if (string.IsNullOrEmpty(physicalPath))
			{
				return base.GetFileData(virtualPath, PathType.Virtual) as PageParserSettings;
			}
			string text = DirectoryNode.NormalizePhysicalPath(physicalPath);
			if (string.IsNullOrEmpty(virtualPath))
			{
				return base.GetFileData(text, PathType.Physical) as PageParserSettings;
			}
			string text2;
			bool flag;
			object fileData = base.GetFileData(virtualPath, PathType.Virtual, out text2, out flag);
			if (flag)
			{
				return fileData as PageParserSettings;
			}
			string text3;
			bool flag2;
			object fileData2 = base.GetFileData(text, PathType.Physical, out text3, out flag2);
			if (flag2)
			{
				return fileData2 as PageParserSettings;
			}
			return ((fileData != null) ? fileData : fileData2) as PageParserSettings;
		}

		// Token: 0x0600A425 RID: 42021 RVA: 0x00423B8E File Offset: 0x00421D8E
		protected override DirectoryNode CreateChildDirectory(DirectoryNode.StorageType storageType, string directoryName, PathType path = PathType.Virtual)
		{
			return new PageParserPathDirectoryNode(storageType, directoryName, path);
		}

		// Token: 0x0600A426 RID: 42022 RVA: 0x00423B98 File Offset: 0x00421D98
		protected override object MergeWildCardData(object currentWildCardData, object newWildCardData)
		{
			return PageParserSettings.MergeEntries(currentWildCardData as PageParserSettings, newWildCardData as PageParserSettings);
		}

		// Token: 0x0600A427 RID: 42023 RVA: 0x00423BAB File Offset: 0x00421DAB
		protected override object MergeFileData(object currentFileData, object newFileData)
		{
			return PageParserSettings.MergeEntries(currentFileData as PageParserSettings, newFileData as PageParserSettings);
		}
	}
}
