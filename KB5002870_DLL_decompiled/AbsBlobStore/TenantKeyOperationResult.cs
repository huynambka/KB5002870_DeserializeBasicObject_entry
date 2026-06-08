using System;
using System.Globalization;

namespace AbsBlobStore;

internal class TenantKeyOperationResult
{
	public Guid RequestId { get; internal set; }

	public TenantKeyOperationErrorCode ErrorCode { get; internal set; }

	public TenantKeyOperationErrorCode ChainedErrorCode { get; internal set; }

	public bool IsSuccess => ErrorCode == TenantKeyOperationErrorCode.Nil;

	public bool IsCancelled => ErrorCode == TenantKeyOperationErrorCode.Canceled;

	public Exception Exception { get; internal set; }

	public TenantKeyType KeyUsed { get; internal set; }

	public TenantKeyData Output { get; internal set; }

	public TenantKeyOperationResult(Guid requestId)
	{
		RequestId = requestId;
		ErrorCode = TenantKeyOperationErrorCode.Uninitialized;
		ChainedErrorCode = TenantKeyOperationErrorCode.Uninitialized;
	}

	internal void CopyFrom(TenantKeyOperationResult other)
	{
		RequestId = other.RequestId;
		ErrorCode = other.ErrorCode;
		Exception = other.Exception;
		KeyUsed = other.KeyUsed;
		Output = other.Output;
	}

	public override string ToString()
	{
		return string.Format(CultureInfo.InvariantCulture, "[RequestId={0}] [ErrorCode={1}] [KeyUsed={2}] [Exception={3}] [Output={4}]", RequestId, ErrorCode, KeyUsed, Exception, (Output == null) ? "null" : Output.KeyIdString);
	}
}
