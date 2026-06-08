using System;
using System.Runtime.Serialization;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.Search.Query;

[Serializable]
[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
public sealed class QueryTransformInvalidPropertyException : SearchQueryException
{
	internal QueryTransformInvalidPropertyException()
		: base(StringResourceManager.GetString(LocStringId.SearchResults_QueryTransformInvalidPropertyExceptionMsg_Error))
	{
	}

	internal QueryTransformInvalidPropertyException(Exception innerEx)
		: base(StringResourceManager.GetString(LocStringId.SearchResults_QueryTransformInvalidPropertyExceptionMsg_Error))
	{
	}

	internal QueryTransformInvalidPropertyException(string strMessage)
		: base(strMessage)
	{
	}

	internal QueryTransformInvalidPropertyException(string strMessage, Exception innerEx)
		: base(strMessage, innerEx)
	{
	}

	private QueryTransformInvalidPropertyException(SerializationInfo info, StreamingContext context)
		: base(info, context)
	{
	}
}
