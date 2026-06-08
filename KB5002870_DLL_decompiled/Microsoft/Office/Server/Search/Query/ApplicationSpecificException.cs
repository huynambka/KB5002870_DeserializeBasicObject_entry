using System;
using System.Runtime.Serialization;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.Search.Query;

[Serializable]
[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
public sealed class ApplicationSpecificException : SearchQueryException, ISerializable
{
	internal enum ExceptionErrorCode
	{
		InvalidMeQuery = 1
	}

	internal ExceptionErrorCode ErrorCode;

	internal ApplicationSpecificException()
		: base(StringResourceManager.GetString(LocStringId.SearchResults_ApplicationSpecificMsg_Error))
	{
	}

	internal ApplicationSpecificException(Exception innerEx)
		: base(StringResourceManager.GetString(LocStringId.SearchResults_ApplicationSpecificMsg_Error), innerEx)
	{
	}

	internal ApplicationSpecificException(string strMessage)
		: base(strMessage)
	{
	}

	internal ApplicationSpecificException(string strMessage, ExceptionErrorCode errorCode)
		: base(strMessage)
	{
		ErrorCode = errorCode;
	}

	internal ApplicationSpecificException(string strMessage, int errorCode)
		: this(strMessage, (ExceptionErrorCode)errorCode)
	{
	}

	internal ApplicationSpecificException(string strMessage, Exception innerEx)
		: base(strMessage, innerEx)
	{
	}

	internal ApplicationSpecificException(SerializationInfo info, StreamingContext context)
		: base(info, context)
	{
		try
		{
			object value = info.GetValue("errorcode", typeof(ExceptionErrorCode));
			if (value != null)
			{
				ErrorCode = (ExceptionErrorCode)value;
			}
		}
		catch (Exception)
		{
		}
	}

	[SecurityPermission(SecurityAction.LinkDemand, Flags = SecurityPermissionFlag.SerializationFormatter)]
	void ISerializable.GetObjectData(SerializationInfo info, StreamingContext context)
	{
		info.AddValue("errorcode", ErrorCode);
		base.GetObjectData(info, context);
	}
}
