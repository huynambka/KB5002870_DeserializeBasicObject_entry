using System;
using System.Runtime.Serialization;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.Search.Analytics;

[DataContract(Namespace = "http://www.microsoft.com/sharepoint/search/KnownTypes/2011/01")]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class QueryReportData : IQueryReportData
{
	private string _query;

	private int _count;

	private Guid _scope;

	[DataMember]
	public string Query
	{
		get
		{
			return _query;
		}
		internal set
		{
			_query = value;
		}
	}

	[DataMember]
	public int Count
	{
		get
		{
			return _count;
		}
		internal set
		{
			_count = value;
		}
	}

	[DataMember]
	public Guid Scope
	{
		get
		{
			return _scope;
		}
		internal set
		{
			_scope = value;
		}
	}

	public QueryReportData()
	{
	}

	internal QueryReportData(string query, int count, Guid scope)
	{
		_query = query;
		_count = count;
		_scope = scope;
	}
}
