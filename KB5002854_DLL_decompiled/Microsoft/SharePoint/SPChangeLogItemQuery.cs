using System.Security.Permissions;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint;

[ClientCallableType(Name = "ChangeLogItemQuery", ValueObject = true, ServerTypeId = "820ED5A1-95F7-493B-88FA-266E9DB920AF")]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class SPChangeLogItemQuery
{
	private string m_viewName;

	private string m_query;

	private string m_queryOptions;

	private string m_changeToken;

	private string m_contains;

	private string m_rowLimit;

	private string m_viewFields;

	[ClientCallable]
	public string ViewName
	{
		get
		{
			return m_viewName;
		}
		set
		{
			m_viewName = value;
		}
	}

	[ClientCallable]
	public string Query
	{
		get
		{
			return m_query;
		}
		set
		{
			m_query = value;
		}
	}

	[ClientCallable]
	public string QueryOptions
	{
		get
		{
			return m_queryOptions;
		}
		set
		{
			m_queryOptions = value;
		}
	}

	[ClientCallable]
	public string ChangeToken
	{
		get
		{
			return m_changeToken;
		}
		set
		{
			m_changeToken = value;
		}
	}

	[ClientCallable]
	public string Contains
	{
		get
		{
			return m_contains;
		}
		set
		{
			m_contains = value;
		}
	}

	[ClientCallable]
	public string RowLimit
	{
		get
		{
			return m_rowLimit;
		}
		set
		{
			m_rowLimit = value;
		}
	}

	[ClientCallable]
	public string ViewFields
	{
		get
		{
			return m_viewFields;
		}
		set
		{
			m_viewFields = value;
		}
	}
}
