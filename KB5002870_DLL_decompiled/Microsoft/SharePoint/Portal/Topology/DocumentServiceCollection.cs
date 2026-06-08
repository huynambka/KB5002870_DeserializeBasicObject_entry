using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Portal.Topology;

[Obsolete]
[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
public class DocumentServiceCollection : ServiceCollection
{
	public new DocumentService this[Guid serviceId] => null;

	internal DocumentServiceCollection(TopologyManager tm)
		: base(tm, DocumentService.ServiceClass)
	{
	}

	internal DocumentServiceCollection(TopologyManager tm, Server server)
		: base(tm, DocumentService.ServiceClass, server)
	{
	}

	public DocumentService Add(DocumentService documentService)
	{
		throw new NotSupportedException();
	}
}
