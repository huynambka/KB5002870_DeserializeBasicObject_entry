using System;
using System.Collections.Generic;
using Microsoft.SharePoint.Administration;

namespace Microsoft.Office.Project.Server.Library.Slapi;

internal class LargeFileUploadCallEvent : SPSimpleUsageEvent
{
	internal string Method;

	internal Guid UploadId;

	internal long FileOffset;

	internal long Length;

	internal Dictionary<string, object> PropertyDictionary
	{
		get
		{
			Dictionary<string, object> dictionary = new Dictionary<string, object>();
			dictionary.Add("Method", Method);
			dictionary.Add("UploadId", UploadId);
			dictionary.Add("FileOffset", FileOffset);
			dictionary.Add("Length", Length);
			return dictionary;
		}
	}

	public LargeFileUploadCallEvent(string pMethod, Guid pUploadId, long pFileOffset, long pLength)
	{
		Method = pMethod;
		UploadId = pUploadId;
		FileOffset = pFileOffset;
		Length = pLength;
	}

	internal LargeFileUploadCallEvent()
	{
	}

	public override void WriteLog()
	{
		SPSimpleUsageEventLog.WriteLog("LargeFileUploadCallEvent", PropertyDictionary);
	}

	public static void WriteLog(string pMethod, Guid pUploadId, long pFileOffset, long pLength)
	{
		Dictionary<string, object> dictionary = new Dictionary<string, object>();
		dictionary.Add("Method", pMethod);
		dictionary.Add("UploadId", pUploadId);
		dictionary.Add("FileOffset", pFileOffset);
		dictionary.Add("Length", pLength);
		SPSimpleUsageEventLog.WriteLog("LargeFileUploadCallEvent", dictionary);
	}
}
