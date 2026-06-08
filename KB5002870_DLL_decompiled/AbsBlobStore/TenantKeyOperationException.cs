using System;

namespace AbsBlobStore;

[Serializable]
public class TenantKeyOperationException : Exception
{
	public TenantKeyOperationErrorCode ErrorCode { get; set; }

	public TenantKeyOperationException(TenantKeyOperationErrorCode errCode, string message)
		: this(errCode, message, null)
	{
	}

	public TenantKeyOperationException(TenantKeyOperationErrorCode errCode, string message, Exception innerEx)
		: base(message, innerEx)
	{
		ErrorCode = errCode;
	}
}
