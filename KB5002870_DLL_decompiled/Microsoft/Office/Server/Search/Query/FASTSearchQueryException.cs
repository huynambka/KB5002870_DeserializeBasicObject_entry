using System;
using System.Runtime.Serialization;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.Search.Query;

[Serializable]
[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
public sealed class FASTSearchQueryException : SearchQueryException
{
	internal FASTSearchQueryException()
		: base(StringResourceManager.GetString(LocStringId.SearchResults_FASTSearchQueryExceptionMsg_Error))
	{
	}

	internal FASTSearchQueryException(Exception innerEx)
		: base(StringResourceManager.GetString(LocStringId.SearchResults_FASTSearchQueryExceptionMsg_Error), innerEx)
	{
	}

	internal FASTSearchQueryException(string strMessage)
		: base(strMessage)
	{
	}

	internal FASTSearchQueryException(string strMessage, Exception innerEx)
		: base(strMessage, innerEx)
	{
	}

	private FASTSearchQueryException(SerializationInfo info, StreamingContext context)
		: base(info, context)
	{
	}
}
