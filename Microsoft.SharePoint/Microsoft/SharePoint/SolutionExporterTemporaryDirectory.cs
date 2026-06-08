using System;
using System.IO;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint
{
	// Token: 0x0200121B RID: 4635
	internal class SolutionExporterTemporaryDirectory : TemporaryDirectory
	{
		// Token: 0x0600B828 RID: 47144 RVA: 0x004AC5D8 File Offset: 0x004AA7D8
		public SolutionExporterTemporaryDirectory(string basePath)
			: base(basePath, "SPSolutionExporter-")
		{
		}

		// Token: 0x0600B829 RID: 47145 RVA: 0x004AC5E8 File Offset: 0x004AA7E8
		public long GetTotalFileSize()
		{
			DirectoryInfo directoryInfo = new DirectoryInfo(base.FullPath);
			return SolutionExporterTemporaryDirectory.GetTotalFileSize(directoryInfo);
		}

		// Token: 0x0600B82A RID: 47146 RVA: 0x004AC688 File Offset: 0x004AA888
		private static long GetTotalFileSize(DirectoryInfo directoryInfo)
		{
			long totalFileSizeSoFar = 0L;
			SecurityContext.RunAsProcess(delegate
			{
				foreach (DirectoryInfo directoryInfo2 in directoryInfo.GetDirectories())
				{
					totalFileSizeSoFar += SolutionExporterTemporaryDirectory.GetTotalFileSize(directoryInfo2);
				}
				foreach (FileInfo fileInfo in directoryInfo.GetFiles())
				{
					totalFileSizeSoFar += fileInfo.Length;
				}
			});
			return totalFileSizeSoFar;
		}
	}
}
