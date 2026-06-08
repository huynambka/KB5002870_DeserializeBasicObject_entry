using System;
using System.Runtime.Serialization;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.Search.Query;

[Serializable]
[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
internal sealed class QueryWebServiceMissingProps : SearchQueryException
{
	internal QueryWebServiceMissingProps()
		: base(StringResourceManager.GetString(LocStringId.SearchResults_QueryWebServiceMissingPropsExceptionMsg_Error))
	{
	}

	internal QueryWebServiceMissingProps(string strMessage)
		: base(strMessage)
	{
	}

	internal QueryWebServiceMissingProps(string strMessage, Exception innerEx)
		: base(strMessage, innerEx)
	{
	}

	private QueryWebServiceMissingProps(SerializationInfo info, StreamingContext context)
		: base(info, context)
	{
	}
}
