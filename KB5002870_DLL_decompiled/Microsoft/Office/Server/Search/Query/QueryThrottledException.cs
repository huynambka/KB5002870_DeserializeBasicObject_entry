using System;
using System.Runtime.Serialization;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.Search.Query;

[Serializable]
[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
public sealed class QueryThrottledException : SearchQueryException
{
	internal QueryThrottledException()
		: base(StringResourceManager.GetString(LocStringId.SearchResults_QueryThrottledExceptionMsg_Error))
	{
	}

	internal QueryThrottledException(Exception innerEx)
		: base(StringResourceManager.GetString(LocStringId.SearchResults_QueryThrottledExceptionMsg_Error), innerEx)
	{
	}

	internal QueryThrottledException(string strMessage)
		: base(strMessage)
	{
	}

	internal QueryThrottledException(string strMessage, Exception innerEx)
		: base(strMessage, innerEx)
	{
	}

	private QueryThrottledException(SerializationInfo info, StreamingContext context)
		: base(info, context)
	{
	}
}
