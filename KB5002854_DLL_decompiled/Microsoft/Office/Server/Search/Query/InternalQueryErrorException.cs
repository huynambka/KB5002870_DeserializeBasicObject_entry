using System;
using System.Runtime.Serialization;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.Search.Query;

[Serializable]
[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
public sealed class InternalQueryErrorException : SearchQueryException
{
	internal InternalQueryErrorException()
		: base(StringResourceManager.GetString(LocStringId.SearchResults_SearchInternalError_Text))
	{
	}

	internal InternalQueryErrorException(Exception innerEx)
		: base(StringResourceManager.GetString(LocStringId.SearchResults_SearchInternalError_Text))
	{
	}

	internal InternalQueryErrorException(string strMessage)
		: base(strMessage)
	{
	}

	internal InternalQueryErrorException(string strMessage, Exception innerEx)
		: base(strMessage, innerEx)
	{
	}

	private InternalQueryErrorException(SerializationInfo info, StreamingContext context)
		: base(info, context)
	{
	}
}
