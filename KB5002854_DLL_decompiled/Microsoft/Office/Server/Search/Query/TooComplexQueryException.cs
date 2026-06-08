using System;
using System.Runtime.Serialization;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.Search.Query;

[Serializable]
[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
public sealed class TooComplexQueryException : SearchQueryException
{
	public TooComplexQueryException()
		: base(StringResourceManager.GetString(LocStringId.SearchResults_TooComplexQueryExceptionMsg_Error))
	{
	}

	public TooComplexQueryException(Exception innerEx)
		: base(StringResourceManager.GetString(LocStringId.SearchResults_TooComplexQueryExceptionMsg_Error), innerEx)
	{
	}

	public TooComplexQueryException(string strMessage)
		: base(strMessage)
	{
	}

	public TooComplexQueryException(string strMessage, Exception innerEx)
		: base(strMessage, innerEx)
	{
	}

	private TooComplexQueryException(SerializationInfo info, StreamingContext context)
		: base(info, context)
	{
	}
}
