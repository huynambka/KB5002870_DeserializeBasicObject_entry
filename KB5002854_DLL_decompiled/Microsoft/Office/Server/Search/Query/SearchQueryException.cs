using System;
using System.Runtime.Serialization;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.Search.Query;

[Serializable]
[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
public class SearchQueryException : Exception
{
	public SearchQueryException()
	{
	}

	public SearchQueryException(string strMessage)
		: base(strMessage)
	{
	}

	public SearchQueryException(string strMessage, Exception innerEx)
		: base(strMessage, innerEx)
	{
	}

	protected SearchQueryException(SerializationInfo info, StreamingContext context)
		: base(info, context)
	{
	}
}
