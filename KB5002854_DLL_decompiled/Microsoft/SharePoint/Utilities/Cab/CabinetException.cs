using System;
using System.IO;
using System.Runtime.Serialization;
using System.Security.Permissions;

namespace Microsoft.SharePoint.Utilities.Cab;

[Serializable]
internal class CabinetException : IOException
{
	private int error;

	private int errorCode;

	internal int Error => error;

	internal int ErrorCode => errorCode;

	internal CabinetException(string message, Exception innerException)
		: this(0, 0, message, innerException)
	{
	}

	internal CabinetException(string message)
		: this(0, 0, message, null)
	{
	}

	internal CabinetException()
		: this(0, 0, null, null)
	{
	}

	internal CabinetException(int error, int errorCode, string message, Exception innerException)
		: base(message, innerException)
	{
		this.error = error;
		this.errorCode = errorCode;
	}

	internal CabinetException(int error, int errorCode, string message)
		: this(error, errorCode, message, null)
	{
	}

	protected CabinetException(SerializationInfo info, StreamingContext context)
		: base(info, context)
	{
		if (info == null)
		{
			throw new ArgumentNullException("info");
		}
		error = info.GetInt32("cabError");
		errorCode = info.GetInt32("cabErrorCode");
	}

	[SecurityPermission(SecurityAction.Demand, SerializationFormatter = true)]
	public override void GetObjectData(SerializationInfo info, StreamingContext context)
	{
		if (info == null)
		{
			throw new ArgumentNullException("info");
		}
		info.AddValue("cabError", error);
		info.AddValue("cabErrorCode", errorCode);
		base.GetObjectData(info, context);
	}

	internal static string GetErrorMessage(int error, int errorCode, bool extracting)
	{
		if (extracting)
		{
			return SPResource.GetString("FailedToUncompressCab");
		}
		return SPResource.GetString("FailedToCompressCab");
	}
}
