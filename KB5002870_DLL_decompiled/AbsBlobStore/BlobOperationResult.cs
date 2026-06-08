using System;

namespace AbsBlobStore;

public class BlobOperationResult
{
	public ErrorCodes ErrorCode { get; internal set; }

	public ErrorCodes ChainedErrorCode { get; internal set; }

	public ErrorCodes PreExecuteErrorCode { get; internal set; }

	public Exception Exception { get; internal set; }

	public string ContentMD5 { get; internal set; }

	internal long? ContentLength { get; set; }

	internal bool ReadFromFarContainer { get; set; }

	internal BlobOperationResult()
	{
		ErrorCode = ErrorCodes.OperationPending;
		ChainedErrorCode = ErrorCodes.Unknown;
	}

	internal void ShallowCopyFrom(BlobOperationResult other)
	{
		CopyValuesFrom(other);
		Exception = other.Exception;
	}

	private void CopyValuesFrom(BlobOperationResult other)
	{
		ErrorCode = other.ErrorCode;
		ChainedErrorCode = other.ChainedErrorCode;
		PreExecuteErrorCode = other.PreExecuteErrorCode;
		ReadFromFarContainer = other.ReadFromFarContainer;
		ContentMD5 = other.ContentMD5;
		ContentLength = other.ContentLength;
	}
}
