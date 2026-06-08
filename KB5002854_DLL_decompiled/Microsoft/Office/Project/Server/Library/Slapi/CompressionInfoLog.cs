using System.Collections.Generic;
using Microsoft.SharePoint.Administration;

namespace Microsoft.Office.Project.Server.Library.Slapi;

internal class CompressionInfoLog : SPSimpleUsageEvent
{
	internal string ServerName;

	internal string DatabaseName;

	internal string FileExtension;

	internal long TotalUncompressedSize;

	internal long TotalCompressedSize;

	internal string CompressionType;

	internal int CompressionLevel;

	internal Dictionary<string, object> PropertyDictionary
	{
		get
		{
			Dictionary<string, object> dictionary = new Dictionary<string, object>();
			dictionary.Add("ServerName", ServerName);
			dictionary.Add("DatabaseName", DatabaseName);
			dictionary.Add("FileExtension", FileExtension);
			dictionary.Add("TotalUncompressedSize", TotalUncompressedSize);
			dictionary.Add("TotalCompressedSize", TotalCompressedSize);
			dictionary.Add("CompressionType", CompressionType);
			dictionary.Add("CompressionLevel", CompressionLevel);
			return dictionary;
		}
	}

	public CompressionInfoLog(string pServerName, string pDatabaseName, string pFileExtension, long pTotalUncompressedSize, long pTotalCompressedSize, string pCompressionType, int pCompressionLevel)
	{
		ServerName = pServerName;
		DatabaseName = pDatabaseName;
		FileExtension = pFileExtension;
		TotalUncompressedSize = pTotalUncompressedSize;
		TotalCompressedSize = pTotalCompressedSize;
		CompressionType = pCompressionType;
		CompressionLevel = pCompressionLevel;
	}

	internal CompressionInfoLog()
	{
	}

	public override void WriteLog()
	{
		SPSimpleUsageEventLog.WriteLog("CompressionInfoLog", PropertyDictionary);
	}

	public static void WriteLog(string pServerName, string pDatabaseName, string pFileExtension, long pTotalUncompressedSize, long pTotalCompressedSize, string pCompressionType, int pCompressionLevel)
	{
		Dictionary<string, object> dictionary = new Dictionary<string, object>();
		dictionary.Add("ServerName", pServerName);
		dictionary.Add("DatabaseName", pDatabaseName);
		dictionary.Add("FileExtension", pFileExtension);
		dictionary.Add("TotalUncompressedSize", pTotalUncompressedSize);
		dictionary.Add("TotalCompressedSize", pTotalCompressedSize);
		dictionary.Add("CompressionType", pCompressionType);
		dictionary.Add("CompressionLevel", pCompressionLevel);
		SPSimpleUsageEventLog.WriteLog("CompressionInfoLog", dictionary);
	}
}
