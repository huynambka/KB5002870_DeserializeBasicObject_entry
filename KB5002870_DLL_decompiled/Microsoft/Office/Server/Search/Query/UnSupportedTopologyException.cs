using System;
using System.Runtime.Serialization;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.Search.Query;

[Serializable]
[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
public sealed class UnSupportedTopologyException : SearchQueryException
{
	internal UnSupportedTopologyException()
		: base(StringResourceManager.GetString(LocStringId.SearchResults_UnsupportedTopologyExceptionMsg_Error))
	{
	}

	internal UnSupportedTopologyException(Exception innerEx)
		: base(StringResourceManager.GetString(LocStringId.SearchResults_UnsupportedTopologyExceptionMsg_Error), innerEx)
	{
	}

	internal UnSupportedTopologyException(string strMessage)
		: base(strMessage)
	{
	}

	internal UnSupportedTopologyException(string strMessage, Exception innerEx)
		: base(strMessage, innerEx)
	{
	}

	private UnSupportedTopologyException(SerializationInfo info, StreamingContext context)
		: base(info, context)
	{
	}
}
