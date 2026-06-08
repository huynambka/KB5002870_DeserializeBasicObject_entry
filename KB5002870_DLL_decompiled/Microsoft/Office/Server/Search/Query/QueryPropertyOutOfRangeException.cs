using System;
using System.Runtime.Serialization;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.Search.Query;

[Serializable]
[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
public sealed class QueryPropertyOutOfRangeException : SearchQueryException
{
	internal QueryPropertyOutOfRangeException(string strPropertyName)
		: base(strPropertyName)
	{
	}

	internal QueryPropertyOutOfRangeException(string strPropertyName, Exception innerEx)
		: base(strPropertyName, innerEx)
	{
	}

	private QueryPropertyOutOfRangeException(SerializationInfo info, StreamingContext context)
		: base(info, context)
	{
	}
}
