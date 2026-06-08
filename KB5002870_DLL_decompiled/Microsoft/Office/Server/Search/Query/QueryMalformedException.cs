using System;
using System.Runtime.Serialization;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.Search.Query;

[Serializable]
[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
public sealed class QueryMalformedException : SearchQueryException
{
	internal QueryMalformedException()
		: base(StringResourceManager.GetString(LocStringId.SearchResults_QueryMalformedExceptionMsg_Error))
	{
	}

	internal QueryMalformedException(Exception innerEx)
		: base(StringResourceManager.GetString(LocStringId.SearchResults_QueryMalformedExceptionMsg_Error), innerEx)
	{
	}

	internal QueryMalformedException(string strMessage)
		: base(strMessage)
	{
	}

	internal QueryMalformedException(string strMessage, Exception innerEx)
		: base(strMessage, innerEx)
	{
	}

	private QueryMalformedException(SerializationInfo info, StreamingContext context)
		: base(info, context)
	{
	}
}
