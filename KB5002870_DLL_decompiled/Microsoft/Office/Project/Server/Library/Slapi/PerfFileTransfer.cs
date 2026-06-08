using System.Collections.Generic;
using Microsoft.SharePoint.Administration;

namespace Microsoft.Office.Project.Server.Library.Slapi;

internal class PerfFileTransfer : SPSimpleUsageEvent
{
	internal bool IsUpload;

	internal long FileSize;

	internal long PutFileOptions;

	internal bool CloneStreamNeeded;

	internal bool CloneUnknownStream;

	internal Dictionary<string, object> PropertyDictionary
	{
		get
		{
			Dictionary<string, object> dictionary = new Dictionary<string, object>();
			dictionary.Add("IsUpload", IsUpload);
			dictionary.Add("FileSize", FileSize);
			dictionary.Add("PutFileOptions", PutFileOptions);
			dictionary.Add("CloneStreamNeeded", CloneStreamNeeded);
			dictionary.Add("CloneUnknownStream", CloneUnknownStream);
			return dictionary;
		}
	}

	public PerfFileTransfer(bool pIsUpload, long pFileSize, long pPutFileOptions, bool pCloneStreamNeeded, bool pCloneUnknownStream)
	{
		IsUpload = pIsUpload;
		FileSize = pFileSize;
		PutFileOptions = pPutFileOptions;
		CloneStreamNeeded = pCloneStreamNeeded;
		CloneUnknownStream = pCloneUnknownStream;
	}

	internal PerfFileTransfer()
	{
	}

	public override void WriteLog()
	{
		SPSimpleUsageEventLog.WriteLog("PerfFileTransfer", PropertyDictionary);
	}

	public static void WriteLog(bool pIsUpload, long pFileSize, long pPutFileOptions, bool pCloneStreamNeeded, bool pCloneUnknownStream)
	{
		Dictionary<string, object> dictionary = new Dictionary<string, object>();
		dictionary.Add("IsUpload", pIsUpload);
		dictionary.Add("FileSize", pFileSize);
		dictionary.Add("PutFileOptions", pPutFileOptions);
		dictionary.Add("CloneStreamNeeded", pCloneStreamNeeded);
		dictionary.Add("CloneUnknownStream", pCloneUnknownStream);
		SPSimpleUsageEventLog.WriteLog("PerfFileTransfer", dictionary);
	}
}
