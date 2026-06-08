using System;
using System.IO;

namespace Microsoft.Office.Project.Server.BusinessLayer.EndUserReportingComponents;

internal class MetadataHelpersFactory : IHelpersFactory
{
	public IRCResourceManager GetUniqueLocalizationProvider()
	{
		return RCResourceManager.Instance;
	}

	public IXLPackage GetXLPackageManager(string prototypeFileFullName, out Stream fileBytes)
	{
		return new XLPackage(fileBytes = GetMemoryStreamFromFile(prototypeFileFullName), prototypeFileFullName, readOnly: false);
	}

	private MemoryStream GetMemoryStreamFromFile(string fileFullName)
	{
		using FileStream fileStream = new FileStream(fileFullName, FileMode.Open, FileAccess.Read);
		MemoryStream memoryStream = new MemoryStream(System.Convert.ToInt32(fileStream.Length));
		byte[] array = new byte[65536];
		for (int num = fileStream.Read(array, 0, array.Length); num != 0; num = fileStream.Read(array, 0, array.Length))
		{
			memoryStream.Write(array, 0, num);
		}
		memoryStream.Flush();
		memoryStream.Position = 0L;
		return memoryStream;
	}
}
