using System;
using System.Collections;
using System.Data.SqlClient;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Portal.Topology;

[Obsolete]
[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
public class DocumentWorkspaceCollection : TopologyObjectCollectionBase
{
	public DocumentWorkspace this[Guid workspaceId] => null;

	internal DocumentWorkspaceCollection(TopologyManager tm)
		: base(tm)
	{
	}

	protected internal DocumentWorkspaceCollection(TopologyManager tm, Service service)
		: base(tm)
	{
	}

	protected override SqlDataReader InitializeSqlCollection()
	{
		throw new NotSupportedException();
	}

	protected override object CreateSqlCollectionItem(SqlDataReader dr)
	{
		throw new NotSupportedException();
	}

	protected override IEnumerator InitializeCollection()
	{
		yield break;
	}

	protected override object CreateCollectionItem(object obj)
	{
		throw new NotSupportedException();
	}

	public DocumentWorkspace Add(DocumentWorkspace documentWorkspace)
	{
		throw new NotSupportedException();
	}

	public void Remove(Guid workspaceId)
	{
	}
}
