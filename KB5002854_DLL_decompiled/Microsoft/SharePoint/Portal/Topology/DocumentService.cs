using System;
using System.Data.SqlClient;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Portal.Topology;

[Obsolete]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class DocumentService : Service
{
	private const string SSLEnabledProperty = "ssl";

	public static readonly Guid ServiceClass = new Guid("{28CC11EC-3E33-4CF8-93B3-4A844CAC4BBF}");

	public DocumentWorkspaceCollection DocumentWorkspaces => new DocumentWorkspaceCollection(base.TopologyManager, this);

	public bool IsSSLEnabled
	{
		get
		{
			return (bool)base.PortalPropertiesXml["ssl"].GetValue(typeof(bool), false);
		}
		set
		{
			base.PortalPropertiesXml["ssl"].SetValue(value);
			base.IsDirty = true;
		}
	}

	public DocumentService(Server server)
		: base(ServiceClass, null, server)
	{
	}

	internal DocumentService(TopologyManager tm, SqlDataReader dr)
		: base(tm, ServiceClass, null)
	{
		throw new NotSupportedException();
	}
}
