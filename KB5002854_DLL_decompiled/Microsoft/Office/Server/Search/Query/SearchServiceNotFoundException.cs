using System;
using System.Runtime.Serialization;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.Search.Query;

[Serializable]
[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
public sealed class SearchServiceNotFoundException : SearchQueryException
{
	internal SearchServiceNotFoundException()
		: base(StringResourceManager.GetString(LocStringId.SearchResults_SearchServiceNotFoundExceptionMsg_Error))
	{
	}

	internal SearchServiceNotFoundException(Exception innerEx)
		: base(StringResourceManager.GetString(LocStringId.SearchResults_SearchServiceNotFoundExceptionMsg_Error), innerEx)
	{
	}

	internal SearchServiceNotFoundException(string strMessage)
		: base(strMessage)
	{
	}

	internal SearchServiceNotFoundException(string strMessage, Exception innerEx)
		: base(strMessage, innerEx)
	{
	}

	private SearchServiceNotFoundException(SerializationInfo info, StreamingContext context)
		: base(info, context)
	{
	}
}
