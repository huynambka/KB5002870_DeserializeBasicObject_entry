using System;
using System.Runtime.Serialization;

namespace Microsoft.SharePoint.Portal.UserProfiles.AdminUI;

[Serializable]
internal class UIException : ApplicationException
{
	public int ErrorCode;

	public UIException(string msg, int ErrorCode)
		: this(msg, ErrorCode, null)
	{
	}

	public UIException(string msg, int ErrorCode, Exception e)
		: base(msg, e)
	{
		this.ErrorCode = ErrorCode;
	}

	protected UIException(SerializationInfo info, StreamingContext context)
		: base(info, context)
	{
	}
}
