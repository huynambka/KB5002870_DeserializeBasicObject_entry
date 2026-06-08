using Microsoft.Office.Server.Utilities;
using Microsoft.SharePoint;

namespace Microsoft.Office.Access.Server;

internal static class SPFolderExtensions
{
	public static bool TryGetFile(this SPFolder folder, string fileName, out SPFile file)
	{
		try
		{
			file = ContentIterator.GetFileInFolder(folder, fileName);
			return file != null;
		}
		catch
		{
			file = null;
			return false;
		}
	}
}
