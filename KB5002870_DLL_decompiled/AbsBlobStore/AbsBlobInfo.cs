using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.IO;

namespace AbsBlobStore;

public class AbsBlobInfo
{
	internal const string AlternateCredsEmptyLog = "empty_altcreds";

	internal const string AlternateCredsSmallerPoolLog = "smaller_pool_altcreds";

	private MemoryStream _absInfoStream;

	private byte[] _absInfoBytes;

	private string _AbsLocatorId;

	internal List<Uri> AlternateDRReadCredentials;

	internal List<Uri> AlternatePrimaryReadCredentials;

	internal BlobContainerGroup AccountSASReadAltContainerGroup;

	public string AbsId => AbsInfo.AbsId;

	public MemoryStream AbsInfoStream
	{
		get
		{
			ThrowIfOperationFailed();
			if (_absInfoStream != null)
			{
				return _absInfoStream;
			}
			if (AbsInfo == null)
			{
				return null;
			}
			_absInfoStream = AbsInfo.Serialize();
			return _absInfoStream;
		}
	}

	public byte[] AbsInfoBytes
	{
		get
		{
			if (_absInfoBytes != null)
			{
				return _absInfoBytes;
			}
			if (AbsInfoStream == null)
			{
				return null;
			}
			_absInfoBytes = AbsInfoStream.ToArray();
			return _absInfoBytes;
		}
	}

	public Stream Data { get; private set; }

	public DecryptionInfo DecryptionInfo
	{
		get
		{
			ThrowIfOperationFailed();
			return AbsInfo.DecryptionInfo;
		}
	}

	public DateTime TimeStamp { get; private set; }

	public BlobOperationResult Result { get; internal set; }

	public ConcurrentBag<Tuple<string, string>> UriBag
	{
		get
		{
			ThrowIfOperationFailed();
			return AbsInfo.UriBag;
		}
	}

	public string AbsLocatorId
	{
		get
		{
			return _AbsLocatorId;
		}
		internal set
		{
			_AbsLocatorId = value;
		}
	}

	public string ExtendedInfoForLog => AbsInfo.ExtendedInfoForLog;

	public int? CompressedSize => AbsInfo.CompressionInfo.CompressedSize;

	public CompressionInfo.CompressionType? CompressionType => AbsInfo.CompressionInfo.Type;

	internal AbsInfo AbsInfo { get; set; }

	public string Partition => AbsInfo.Partition;

	internal string TestContentMD5 { get; set; }

	private AbsBlobInfo()
	{
	}

	public static AbsBlobInfo ForValidate(string absId, Stream absInfoStream, string absLocatorId, List<Uri> alternateDRReadCredentials, List<Uri> alternatePrimaryReadCredentials)
	{
		return ForGet(absId, absInfoStream, null, absLocatorId, alternateDRReadCredentials, alternatePrimaryReadCredentials);
	}

	public static AbsBlobInfo ForValidate<T>(byte[] absConfigLocatorBytes, string absConfigLocatorLocationId, List<Uri> alternateDRReadCredentials, List<Uri> alternatePrimaryReadCredentials) where T : AbsConfig, new()
	{
		AbsConfigBlobLocator<T> absConfigBlobLocator = AbsConfigBlobLocator<T>.Deserialize(absConfigLocatorBytes);
		using MemoryStream absInfoStream = new MemoryStream(absConfigBlobLocator.AbsInfo);
		AbsBlobInfo absBlobInfo = ForGet(absConfigBlobLocator.AbsId, absInfoStream, null, absConfigLocatorLocationId, alternateDRReadCredentials, alternatePrimaryReadCredentials);
		absBlobInfo.AbsInfo.Partition = absConfigBlobLocator.Partition;
		return absBlobInfo;
	}

	public static AbsBlobInfo ForGet(string absId, Stream absInfoStream, Stream data)
	{
		return ForGet(absId, absInfoStream, data, null, null, null);
	}

	public static AbsBlobInfo ForGet(string absId, Stream absInfoStream, Stream data, string absLocatorId, List<Uri> alternateDRReadCredentials)
	{
		return ForGet(absId, absInfoStream, data, absLocatorId, alternateDRReadCredentials, null);
	}

	public static AbsBlobInfo ForGet(string absId, Stream absInfoStream, Stream data, string absLocatorId, List<Uri> alternateDRReadCredentials, List<Uri> alternatePrimaryReadCredentials)
	{
		if (absInfoStream == null)
		{
			throw new ArgumentException("AbsBlobInfo.ForGet: null absInfoStream.");
		}
		if (string.IsNullOrEmpty(absId))
		{
			throw new ArgumentException("AbsBlobInfo.ForGet: null AbsId.");
		}
		AbsBlobInfo absBlobInfo = new AbsBlobInfo();
		absBlobInfo.AbsInfo = AbsInfo.Deserialize(absInfoStream);
		absBlobInfo.Data = data;
		absBlobInfo.Result = new BlobOperationResult();
		absBlobInfo.AlternateDRReadCredentials = alternateDRReadCredentials;
		absBlobInfo.AlternatePrimaryReadCredentials = alternatePrimaryReadCredentials;
		absBlobInfo.AbsLocatorId = absLocatorId;
		AbsBlobInfo absBlobInfo2 = absBlobInfo;
		absBlobInfo2.AbsInfo.AbsId = absId;
		return absBlobInfo2;
	}

	public static AbsBlobInfo ForWrite(Stream data)
	{
		AbsBlobInfo absBlobInfo = new AbsBlobInfo();
		absBlobInfo.Data = data;
		absBlobInfo.Result = new BlobOperationResult();
		return absBlobInfo;
	}

	public static AbsBlobInfo ForDelete(string absId, Stream absInfoStream, DateTime timeStamp)
	{
		return ForDelete(absId, absInfoStream, timeStamp, null);
	}

	public static AbsBlobInfo ForDelete(string absId, Stream absInfoStream, DateTime timeStamp, string absLocatorId)
	{
		if (absId == null || absInfoStream == null)
		{
			throw new ArgumentException("AbsBlobInfo.ForDelete: absId or absInfoStream is null.");
		}
		AbsBlobInfo absBlobInfo = new AbsBlobInfo();
		absBlobInfo.AbsInfo = AbsInfo.Deserialize(absInfoStream);
		absBlobInfo.TimeStamp = timeStamp;
		absBlobInfo.Result = new BlobOperationResult();
		absBlobInfo.AbsLocatorId = absLocatorId;
		AbsBlobInfo absBlobInfo2 = absBlobInfo;
		absBlobInfo2.AbsInfo.AbsId = absId;
		return absBlobInfo2;
	}

	private void ThrowIfOperationFailed()
	{
		if (Result.ErrorCode == ErrorCodes.Nil)
		{
			return;
		}
		throw new ErrorException(ErrorCodes.ValueInaccessibleBecauseOperationFailed, Result.ErrorCode.ToString());
	}

	public string AlternateCredUriForLog(ContainerGroupMemberType altCredsType)
	{
		if (AccountSASReadAltContainerGroup != null)
		{
			BlobContainer blobContainer = ((altCredsType == ContainerGroupMemberType.NearContainer) ? AccountSASReadAltContainerGroup.NearContainer : AccountSASReadAltContainerGroup.FarContainer);
			return blobContainer.GetReadSasUri().ForLog();
		}
		List<Uri> list = ((altCredsType == ContainerGroupMemberType.NearContainer) ? AlternatePrimaryReadCredentials : AlternateDRReadCredentials);
		if (list == null || list.Count == 0)
		{
			return "empty_altcreds";
		}
		if (AbsInfo.ContainerIndex >= list.Count)
		{
			return "smaller_pool_altcreds";
		}
		return list[AbsInfo.ContainerIndex].ForLog();
	}
}
