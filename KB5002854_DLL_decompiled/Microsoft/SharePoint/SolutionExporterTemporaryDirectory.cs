using System.IO;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint;

internal class SolutionExporterTemporaryDirectory : TemporaryDirectory
{
	public SolutionExporterTemporaryDirectory(string basePath)
		: base(basePath, "SPSolutionExporter-")
	{
	}

	public long GetTotalFileSize()
	{
		DirectoryInfo directoryInfo = new DirectoryInfo(base.FullPath);
		return GetTotalFileSize(directoryInfo);
	}

	private static long GetTotalFileSize(DirectoryInfo directoryInfo)
	{
		long totalFileSizeSoFar = 0L;
		SecurityContext.RunAsProcess(delegate
		{
			DirectoryInfo[] directories = directoryInfo.GetDirectories();
			foreach (DirectoryInfo directoryInfo2 in directories)
			{
				totalFileSizeSoFar += GetTotalFileSize(directoryInfo2);
			}
			FileInfo[] files = directoryInfo.GetFiles();
			foreach (FileInfo fileInfo in files)
			{
				totalFileSizeSoFar += fileInfo.Length;
			}
		});
		return totalFileSizeSoFar;
	}
}
