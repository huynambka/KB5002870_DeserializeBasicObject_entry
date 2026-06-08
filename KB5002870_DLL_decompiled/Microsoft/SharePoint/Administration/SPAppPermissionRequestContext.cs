using System;
using System.Security.Permissions;
using System.Xml.Linq;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration;

[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class SPAppPermissionRequestContext
{
	private byte[] m_tenantScopedPermissions;

	public string AppId { get; internal set; }

	public SPAppPrincipal AppPrincipal { get; internal set; }

	public XElement PermissionRequestXml { get; internal set; }

	public string PermissionScopeString { get; internal set; }

	internal bool IsImplicitFlow { get; set; }

	public event EventHandler<SPAppPermissionRequestEventArgs> PermissionGranting;

	public event EventHandler<SPAppPermissionRequestEventArgs> PermissionGrant;

	internal SPAppPermissionRequestContext()
	{
	}

	internal void OnPermissionGranting(SPAppPermissionRequestEventArgs args)
	{
		if (this.PermissionGranting != null)
		{
			this.PermissionGranting(this, args);
		}
	}

	internal void OnPermissionGrant(SPAppPermissionRequestEventArgs args)
	{
		if (this.PermissionGrant != null)
		{
			this.PermissionGrant(this, args);
		}
	}

	public byte[] GetTenantScopedPermissions()
	{
		return m_tenantScopedPermissions;
	}

	public void SetTenantScopedPermissions(byte[] value)
	{
		m_tenantScopedPermissions = value;
	}
}
