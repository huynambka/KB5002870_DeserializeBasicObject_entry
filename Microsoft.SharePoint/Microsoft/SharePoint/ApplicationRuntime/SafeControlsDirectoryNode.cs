using System;

namespace Microsoft.SharePoint.ApplicationRuntime
{
	// Token: 0x02000FCC RID: 4044
	internal class SafeControlsDirectoryNode : DirectoryNode
	{
		// Token: 0x0600A41A RID: 42010 RVA: 0x00423A21 File Offset: 0x00421C21
		private SafeControlsDirectoryNode(DirectoryNode.StorageType storageType, string virtualPath, PathType pathType = PathType.Virtual)
			: base(storageType, virtualPath, pathType)
		{
		}

		// Token: 0x0600A41B RID: 42011 RVA: 0x00423A2C File Offset: 0x00421C2C
		internal static SafeControlsDirectoryNode CreateRootNode()
		{
			return new SafeControlsDirectoryNode(DirectoryNode.StorageType.Root, "/", PathType.Virtual);
		}

		// Token: 0x0600A41C RID: 42012 RVA: 0x00423A3C File Offset: 0x00421C3C
		internal bool IsSafeControl(bool isAppWeb, string virtualPath)
		{
			bool flag = false;
			SafeControlConfigUserControlEntry safeControlConfigUserControlEntry = base.GetFileData(virtualPath, PathType.Virtual) as SafeControlConfigUserControlEntry;
			if (safeControlConfigUserControlEntry != null)
			{
				flag = safeControlConfigUserControlEntry.IsSafe;
				if (flag && isAppWeb && !safeControlConfigUserControlEntry.SafeForAppWeb)
				{
					flag = false;
				}
			}
			return flag;
		}

		// Token: 0x0600A41D RID: 42013 RVA: 0x00423A74 File Offset: 0x00421C74
		internal bool AllowRemoteDesigner(string virtualPath)
		{
			bool flag = false;
			SafeControlConfigUserControlEntry safeControlConfigUserControlEntry = base.GetFileData(virtualPath, PathType.Virtual) as SafeControlConfigUserControlEntry;
			if (safeControlConfigUserControlEntry != null)
			{
				flag = safeControlConfigUserControlEntry.AllowRemoteDesigner;
			}
			return flag;
		}

		// Token: 0x0600A41E RID: 42014 RVA: 0x00423A9C File Offset: 0x00421C9C
		internal bool SafeAgainstScript(string virtualPath)
		{
			bool flag = false;
			SafeControlConfigUserControlEntry safeControlConfigUserControlEntry = base.GetFileData(virtualPath, PathType.Virtual) as SafeControlConfigUserControlEntry;
			if (safeControlConfigUserControlEntry != null)
			{
				flag = safeControlConfigUserControlEntry.SafeAgainstScript;
			}
			return flag;
		}

		// Token: 0x0600A41F RID: 42015 RVA: 0x00423AC4 File Offset: 0x00421CC4
		protected override DirectoryNode CreateChildDirectory(DirectoryNode.StorageType storageType, string directoryName, PathType pathType = PathType.Virtual)
		{
			return new SafeControlsDirectoryNode(storageType, directoryName, pathType);
		}

		// Token: 0x0600A420 RID: 42016 RVA: 0x00423ACE File Offset: 0x00421CCE
		protected override object MergeWildCardData(object currentWildCardData, object newWildCardData)
		{
			return SafeControlConfigUserControlEntry.MergeEntries(currentWildCardData as SafeControlConfigUserControlEntry, newWildCardData as SafeControlConfigUserControlEntry);
		}

		// Token: 0x0600A421 RID: 42017 RVA: 0x00423AE1 File Offset: 0x00421CE1
		protected override object MergeFileData(object currentFileData, object newFileData)
		{
			return SafeControlConfigUserControlEntry.MergeEntries(currentFileData as SafeControlConfigUserControlEntry, newFileData as SafeControlConfigUserControlEntry);
		}
	}
}
