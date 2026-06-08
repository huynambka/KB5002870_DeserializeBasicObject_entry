namespace Microsoft.SharePoint.ApplicationRuntime;

internal class PageParserPathDirectoryNode : DirectoryNode
{
	private PageParserPathDirectoryNode(StorageType storageType, string path, PathType pathType = PathType.Virtual)
		: base(storageType, path, pathType)
	{
	}

	internal static PageParserPathDirectoryNode CreateRootNode()
	{
		return new PageParserPathDirectoryNode(StorageType.Root, "/");
	}

	internal PageParserSettings GetPageParserSettings(string virtualPath, string physicalPath = "")
	{
		if (!string.IsNullOrEmpty(physicalPath))
		{
			string path = DirectoryNode.NormalizePhysicalPath(physicalPath);
			if (string.IsNullOrEmpty(virtualPath))
			{
				return GetFileData(path, PathType.Physical) as PageParserSettings;
			}
			string matchedDirectoryName;
			bool isExactMatched;
			object fileData = GetFileData(virtualPath, PathType.Virtual, out matchedDirectoryName, out isExactMatched);
			if (isExactMatched)
			{
				return fileData as PageParserSettings;
			}
			string matchedDirectoryName2;
			bool isExactMatched2;
			object fileData2 = GetFileData(path, PathType.Physical, out matchedDirectoryName2, out isExactMatched2);
			if (isExactMatched2)
			{
				return fileData2 as PageParserSettings;
			}
			return ((fileData != null) ? fileData : fileData2) as PageParserSettings;
		}
		return GetFileData(virtualPath, PathType.Virtual) as PageParserSettings;
	}

	protected override DirectoryNode CreateChildDirectory(StorageType storageType, string directoryName, PathType path = PathType.Virtual)
	{
		return new PageParserPathDirectoryNode(storageType, directoryName, path);
	}

	protected override object MergeWildCardData(object currentWildCardData, object newWildCardData)
	{
		return PageParserSettings.MergeEntries(currentWildCardData as PageParserSettings, newWildCardData as PageParserSettings);
	}

	protected override object MergeFileData(object currentFileData, object newFileData)
	{
		return PageParserSettings.MergeEntries(currentFileData as PageParserSettings, newFileData as PageParserSettings);
	}
}
