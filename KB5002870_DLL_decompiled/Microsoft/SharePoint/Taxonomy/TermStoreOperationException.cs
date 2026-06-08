using System;
using System.Runtime.Serialization;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Taxonomy;

[Serializable]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class TermStoreOperationException : Exception
{
	private const int HRESULT_HEADER_BITS = -2147180544;

	private const int HRESULT_HEADER_MASK = -8192;

	internal TermStoreOperationExceptionId ExceptionId
	{
		get
		{
			if ((base.HResult & -8192) != -2147180544)
			{
				return TermStoreOperationExceptionId.GeneralError;
			}
			return (TermStoreOperationExceptionId)(base.HResult & 0x1FFF);
		}
		private set
		{
			if ((value & (TermStoreOperationExceptionId)(-8192)) != TermStoreOperationExceptionId.GeneralError)
			{
				throw new ArgumentOutOfRangeException("value");
			}
			base.HResult = (int)((TermStoreOperationExceptionId)(-2147180544) | value);
		}
	}

	public TermStoreOperationException()
	{
	}

	public TermStoreOperationException(string message)
		: base(message)
	{
	}

	public TermStoreOperationException(string message, Exception innerException)
		: base(message, innerException)
	{
	}

	internal TermStoreOperationException(string message, TermStoreOperationExceptionId exceptionId, Exception innerException = null)
		: base(message, innerException)
	{
		ExceptionId = exceptionId;
	}

	private TermStoreOperationException(SerializationInfo info, StreamingContext context)
		: base(info, context)
	{
	}
}
