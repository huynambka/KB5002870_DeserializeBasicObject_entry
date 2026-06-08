using System;
using System.Runtime.Serialization;

namespace Microsoft.SharePoint.FileSync;

[Serializable]
internal class SyncUnableToProcessQueryResultsException : SyncServerException
{
	public bool IsDeterministic
	{
		get
		{
			switch (base.SyncError)
			{
			case 3006:
			case 3022:
			case 3024:
			case 4017:
				return true;
			case 3021:
			case 3023:
			case 3042:
				return false;
			default:
				return true;
			}
		}
	}

	internal ResyncNeededType ResyncNeededType
	{
		get
		{
			switch (base.SyncError)
			{
			case 3006:
			case 3021:
			case 3022:
			case 3042:
			case 4017:
				return ResyncNeededType.DifferentialUpload;
			case 3023:
			case 3024:
			case 3037:
				return ResyncNeededType.Reupload;
			case 4024:
				return ResyncNeededType.ResetReupload;
			default:
				return ResyncNeededType.Reupload;
			}
		}
	}

	internal SecurityResyncReason SecurityResyncReason { get; set; }

	public SyncUnableToProcessQueryResultsException(int errorCode)
		: base(errorCode)
	{
	}

	public SyncUnableToProcessQueryResultsException(int errorCode, Exception innerException)
		: base(errorCode, innerException)
	{
	}

	public SyncUnableToProcessQueryResultsException(int errorCode, string message)
		: base(errorCode, message)
	{
	}

	public SyncUnableToProcessQueryResultsException(int errorCode, string message, SecurityResyncReason reason)
		: base(errorCode, message)
	{
		SecurityResyncReason = reason;
	}

	public SyncUnableToProcessQueryResultsException(int errorCode, string message, Exception innerException)
		: base(errorCode, message, innerException)
	{
	}

	public SyncUnableToProcessQueryResultsException(string message)
		: base(message)
	{
	}

	public SyncUnableToProcessQueryResultsException(string message, Exception inner)
		: base(message, inner)
	{
	}

	protected SyncUnableToProcessQueryResultsException(SerializationInfo info, StreamingContext context)
		: base(info, context)
	{
	}
}
