using System;
using System.Security.Permissions;

namespace Microsoft.SharePoint.Publishing.Internal.WebControls;

[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
[Serializable]
public class SMQueryParams
{
	internal enum QueryType
	{
		SimpleList,
		CrossList,
		Search
	}

	private const string DefaultBaseType = "<Lists BaseType=\"1\" Hidden=\"TRUE\"/>";

	private bool isRecursive = true;

	private string viewFieldsXml = string.Empty;

	private string queryText;

	private string listBaseType;

	private string smtScopeObjectId;

	private uint rowLimit = 500u;

	private string queryId;

	private string queryTitle;

	internal bool IsRecursive
	{
		get
		{
			return isRecursive;
		}
		set
		{
			isRecursive = value;
		}
	}

	internal string ViewFieldsXml
	{
		get
		{
			return viewFieldsXml;
		}
		set
		{
			viewFieldsXml = value;
		}
	}

	internal string QueryText
	{
		get
		{
			return queryText;
		}
		set
		{
			queryText = value;
		}
	}

	internal string ListBaseType
	{
		get
		{
			if (string.IsNullOrEmpty(listBaseType))
			{
				listBaseType = "<Lists BaseType=\"1\" Hidden=\"TRUE\"/>";
			}
			return listBaseType;
		}
		set
		{
			listBaseType = value;
		}
	}

	internal string SmtScopeObjectId
	{
		get
		{
			return smtScopeObjectId;
		}
		set
		{
			smtScopeObjectId = value;
		}
	}

	internal uint RowLimit => rowLimit;

	internal string QueryId
	{
		get
		{
			return queryId;
		}
		set
		{
			queryId = value;
		}
	}

	internal string QueryTitle
	{
		get
		{
			return queryTitle;
		}
		set
		{
			queryTitle = value;
		}
	}
}
