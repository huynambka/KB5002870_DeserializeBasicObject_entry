using Microsoft.SharePoint.Library;

namespace Microsoft.SharePoint.Utilities;

internal static class StorePathFactory
{
	internal static void ConvertUnsafe(string url, out StorePath storePath)
	{
		storePath.strPath = url;
	}
}
