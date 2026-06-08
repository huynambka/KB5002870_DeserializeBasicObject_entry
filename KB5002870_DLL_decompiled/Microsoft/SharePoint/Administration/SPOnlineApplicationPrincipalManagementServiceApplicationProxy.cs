using System;
using System.Globalization;
using System.Runtime.InteropServices;

namespace Microsoft.SharePoint.Administration;

[Guid("4fc7653d-d140-4f96-9451-ad4469520a87")]
internal sealed class SPOnlineApplicationPrincipalManagementServiceApplicationProxy : SPServiceApplicationProxy
{
	[Persisted]
	private Uri m_onlineTenantUri;

	public override string TypeName => SPResource.GetString(CultureInfo.CurrentCulture, "SPOnlineApplicationPrincipalManagementServiceApplicationProxyTypeName");

	public Uri OnlineTenantUri => m_onlineTenantUri;

	public SPOnlineApplicationPrincipalManagementServiceApplicationProxy()
	{
	}

	internal SPOnlineApplicationPrincipalManagementServiceApplicationProxy(string name, SPOnlineApplicationPrincipalManagementServiceProxy serviceProxy, Uri onlineTenantUri)
		: base(name, serviceProxy)
	{
		if (null == onlineTenantUri)
		{
			throw new ArgumentNullException("onlineTenantUri");
		}
		m_onlineTenantUri = onlineTenantUri;
	}

	internal static SPOnlineApplicationPrincipalManagementServiceApplicationProxy GetServiceApplicationProxy(SPServiceContext serviceContext)
	{
		if (null == serviceContext)
		{
			throw new ArgumentNullException("serviceContext");
		}
		return serviceContext.GetDefaultProxy(typeof(SPOnlineApplicationPrincipalManagementServiceApplicationProxy)) as SPOnlineApplicationPrincipalManagementServiceApplicationProxy;
	}
}
