using System.IO;
using System.Web.Hosting;

namespace Microsoft.Office.Web.Common;

public static class PathFinder
{
	public delegate string AbsolutePathResolver(string assemblyPath);

	public static AbsolutePathResolver GetAbsolutePathDelegate = GetAbsolutePathForAuxilliaryFilesInternal;

	public static string GetAbsolutePathForAuxilliaryFiles(string assemblyPath)
	{
		return GetAbsolutePathDelegate(assemblyPath);
	}

	internal static string GetAbsolutePathForAuxilliaryFilesInternal(string assemblyPath)
	{
		string text = HostingEnvironment.MapPath("~");
		if (string.IsNullOrEmpty(text))
		{
			text = Path.GetDirectoryName(assemblyPath);
		}
		return text;
	}
}
