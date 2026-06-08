using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Portal.Topology;

[Obsolete]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class DocumentWorkspace : TopologyObjectBase
{
	public Guid PortalUrlId
	{
		get
		{
			return Guid.Empty;
		}
		set
		{
			throw new NotSupportedException();
		}
	}

	public string Name
	{
		get
		{
			return null;
		}
		set
		{
			throw new NotSupportedException();
		}
	}

	public string Url
	{
		get
		{
			return null;
		}
		set
		{
			throw new NotSupportedException();
		}
	}

	public DocumentService DocumentService
	{
		get
		{
			return null;
		}
		set
		{
			throw new NotSupportedException();
		}
	}

	public DocumentWorkspace(string name, string url, DocumentService documentService)
	{
	}

	public override void Commit(bool force)
	{
		throw new NotSupportedException();
	}
}
