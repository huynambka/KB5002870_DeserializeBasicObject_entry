using System;
using System.IO;
using System.Threading;
using Microsoft.Office.Server.Diagnostics;

namespace Microsoft.SharePoint.Publishing;

[Serializable]
internal class InTransferInfo
{
	[NonSerialized]
	private FileStream writeStream;

	[NonSerialized]
	private object lockObject = new object();

	[NonSerialized]
	private bool writingStarted;

	[NonSerialized]
	private bool writingFinished;

	[NonSerialized]
	private int blockingCallTimeOut = 200;

	[NonSerialized]
	private DataFetched dataFetched;

	[NonSerialized]
	private BlobCacheEntry cacheEntry;

	private string tempFilePath;

	private string localPath;

	[NonSerialized]
	private bool isDeleted;

	[NonSerialized]
	private SPUserToken userToken;

	internal DataFetched DataFetched
	{
		get
		{
			return dataFetched;
		}
		set
		{
			dataFetched = value;
		}
	}

	internal BlobCacheEntry CacheEntry
	{
		get
		{
			return cacheEntry;
		}
		set
		{
			cacheEntry = value;
		}
	}

	internal string TempFilePath
	{
		get
		{
			return tempFilePath;
		}
		set
		{
			tempFilePath = value;
		}
	}

	internal string LocalPath
	{
		get
		{
			return localPath;
		}
		set
		{
			localPath = value;
		}
	}

	public bool Deleted
	{
		get
		{
			return isDeleted;
		}
		set
		{
			isDeleted = value;
		}
	}

	public SPUserToken UserToken
	{
		get
		{
			return userToken;
		}
		set
		{
			userToken = value;
		}
	}

	private InTransferInfo()
	{
	}

	public static InTransferInfo CreateInstance(string tempPath, BlobCacheEntry target, int timeOut)
	{
		return CreateInstance(tempPath, target, null, timeOut);
	}

	public static InTransferInfo CreateInstance(string tempPath, BlobCacheEntry target, SPUserToken transferUserToken, int timeOut)
	{
		InTransferInfo inTransferInfo = new InTransferInfo();
		inTransferInfo.CacheEntry = target;
		inTransferInfo.TempFilePath = tempPath;
		inTransferInfo.LocalPath = target.LocalPath;
		inTransferInfo.CacheEntry = target;
		inTransferInfo.UserToken = transferUserToken;
		inTransferInfo.blockingCallTimeOut = timeOut;
		BlobCache.CreateBlankFile(tempPath, target.Size);
		inTransferInfo.DataFetched = new DataFetched(target.Size);
		inTransferInfo.writeStream = new FileStream(inTransferInfo.TempFilePath, FileMode.OpenOrCreate, FileAccess.Write, FileShare.Read);
		return inTransferInfo;
	}

	public int Read(FileStream fs, byte[] rawData, int length)
	{
		long position = fs.Position;
		long num = checked(fs.Position + length - 1);
		while (!writingFinished && (!writingStarted || !DataFetched.IsDataRangeFetched(position, num)))
		{
			lock (lockObject)
			{
				if (!writingFinished && (!writingStarted || !DataFetched.IsDataRangeFetched(position, num)))
				{
					ULS.SendTraceTag(1651323758u, ULSCat.msoulscat_CMS_Caching, ULSTraceLevel.VerboseEx, "Read : Required Data (from {0} to {1}) not available yet hence waiting...", position, num, blockingCallTimeOut);
					Monitor.Wait(lockObject, blockingCallTimeOut);
				}
			}
		}
		return fs.Read(rawData, 0, length);
	}

	public void WaitForFirstWrite()
	{
		while (!writingStarted)
		{
			lock (lockObject)
			{
				if (writingStarted)
				{
					break;
				}
				Monitor.Wait(lockObject);
			}
		}
	}

	public long Seek(FileStream fs, long byteOffset)
	{
		WaitForFirstWrite();
		while (!writingFinished && !dataFetched.CanSeekTo(byteOffset))
		{
			lock (lockObject)
			{
				if (!writingFinished && !dataFetched.CanSeekTo(byteOffset))
				{
					ULS.SendTraceTag(1651323759u, ULSCat.msoulscat_CMS_Caching, ULSTraceLevel.VerboseEx, "Seek : Required Data (at offset {0}) not available yet hence waiting for {1} ms...", byteOffset, blockingCallTimeOut);
					Monitor.Wait(lockObject, blockingCallTimeOut);
				}
			}
		}
		ULS.SendTraceTag(1651323760u, ULSCat.msoulscat_CMS_Caching, ULSTraceLevel.Verbose, "Seek : Required Data (at offset {0}) is available. Seeking ....", byteOffset);
		return fs.Seek(byteOffset, SeekOrigin.Begin);
	}

	public void Write(byte[] rawData, long fromByte, long toByte)
	{
		int num = checked((int)(1 + toByte - fromByte));
		if (num <= 0)
		{
			throw new ArgumentException("fromByte > toByte");
		}
		if (rawData == null || rawData.Length < num)
		{
			throw new ArgumentException("rawData");
		}
		if (writeStream.Position != fromByte)
		{
			ULS.SendTraceTag(1651323761u, ULSCat.msoulscat_CMS_Caching, ULSTraceLevel.Verbose, "The pointer to write not in the required position so seeking from {0} to {1}", writeStream.Position, fromByte);
			writeStream.Seek(fromByte, SeekOrigin.Begin);
		}
		writeStream.Write(rawData, 0, num);
		dataFetched.AddRange(fromByte, toByte);
		writingStarted = true;
		lock (lockObject)
		{
			Monitor.PulseAll(lockObject);
		}
	}

	internal FileStream CreateReadStream()
	{
		ULS.SendTraceTag(946698106u, ULSCat.msoulscat_CMS_Caching, ULSTraceLevel.Verbose, "Opening temp file '{0}' for read.", TempFilePath);
		return new FileStream(TempFilePath, FileMode.Open, FileAccess.Read, FileShare.ReadWrite | FileShare.Delete);
	}

	internal void CloseWriteStream()
	{
		writingFinished = true;
		writeStream.Close();
		lock (lockObject)
		{
			Monitor.PulseAll(lockObject);
		}
	}

	internal bool CloseWriteStreamAndDeleteFile()
	{
		CloseWriteStream();
		return DeleteTempFile();
	}

	internal bool DeleteTempFile()
	{
		bool result = false;
		try
		{
			File.Delete(TempFilePath);
			result = true;
		}
		catch (IOException ex)
		{
			ULS.SendTraceTag(1701475633u, ULSCat.msoulscat_CMS_Caching, ULSTraceLevel.Medium, "Failed to delete temp file '{0}'.  Leaving in list to be deleted later.. Exception Message: {1}", TempFilePath, ex.Message);
		}
		return result;
	}
}
