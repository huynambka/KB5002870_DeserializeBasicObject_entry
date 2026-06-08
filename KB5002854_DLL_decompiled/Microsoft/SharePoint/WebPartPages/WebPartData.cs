using System.Globalization;
using System.IO;
using Microsoft.SharePoint.Administration;

namespace Microsoft.SharePoint.WebPartPages;

internal class WebPartData
{
	private static SPVolatileCache<string, CultureInfo> __cultureTable = new SPVolatileCache<string, CultureInfo>();

	public string FilePath;

	public string Title;

	public string Description;

	public string PartImageLink;

	public string FileName;

	public CultureInfo Culture;

	public string Assembly;

	public string TypeName;

	private CultureInfo GetCultureFromDirName(string dirName)
	{
		if (!__cultureTable.TryGetValue(dirName, out var retval))
		{
			try
			{
				retval = (__cultureTable[dirName] = new CultureInfo(dirName));
			}
			catch
			{
				retval = CultureInfo.InvariantCulture;
			}
		}
		return retval;
	}

	public static WebPartData InitWebPartDataFromFile(string filePath)
	{
		WebPartData webPartData = new WebPartData();
		int num = filePath.LastIndexOf(Path.DirectorySeparatorChar);
		CultureInfo culture = CultureInfo.InvariantCulture;
		if (num > 0)
		{
			int num2 = filePath.LastIndexOf(Path.DirectorySeparatorChar, num - 1, num - 1);
			string dirName = filePath.Substring(num2 + 1, num - num2 - 1);
			culture = webPartData.GetCultureFromDirName(dirName);
		}
		webPartData.FilePath = filePath.ToLower(CultureInfo.InvariantCulture);
		webPartData.FileName = filePath.Substring(num + 1);
		webPartData.Culture = culture;
		return webPartData;
	}
}
