using System;
using System.Globalization;
using System.Runtime.InteropServices;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x0200062B RID: 1579
	[Guid("4fc7653d-d140-4f96-9451-ad4469520a87")]
	internal sealed class SPOnlineApplicationPrincipalManagementServiceApplicationProxy : SPServiceApplicationProxy
	{
		// Token: 0x06003EC0 RID: 16064 RVA: 0x001FE394 File Offset: 0x001FC594
		public SPOnlineApplicationPrincipalManagementServiceApplicationProxy()
		{
		}

		// Token: 0x06003EC1 RID: 16065 RVA: 0x001FE39C File Offset: 0x001FC59C
		internal SPOnlineApplicationPrincipalManagementServiceApplicationProxy(string name, SPOnlineApplicationPrincipalManagementServiceProxy serviceProxy, Uri onlineTenantUri)
			: base(name, serviceProxy)
		{
			if (null == onlineTenantUri)
			{
				throw new ArgumentNullException("onlineTenantUri");
			}
			this.m_onlineTenantUri = onlineTenantUri;
		}

		// Token: 0x17001152 RID: 4434
		// (get) Token: 0x06003EC2 RID: 16066 RVA: 0x001FE3C1 File Offset: 0x001FC5C1
		public override string TypeName
		{
			get
			{
				return SPResource.GetString(CultureInfo.CurrentCulture, "SPOnlineApplicationPrincipalManagementServiceApplicationProxyTypeName", new object[0]);
			}
		}

		// Token: 0x17001153 RID: 4435
		// (get) Token: 0x06003EC3 RID: 16067 RVA: 0x001FE3D8 File Offset: 0x001FC5D8
		public Uri OnlineTenantUri
		{
			get
			{
				return this.m_onlineTenantUri;
			}
		}

		// Token: 0x06003EC4 RID: 16068 RVA: 0x001FE3E0 File Offset: 0x001FC5E0
		internal static SPOnlineApplicationPrincipalManagementServiceApplicationProxy GetServiceApplicationProxy(SPServiceContext serviceContext)
		{
			if (null == serviceContext)
			{
				throw new ArgumentNullException("serviceContext");
			}
			return serviceContext.GetDefaultProxy(typeof(SPOnlineApplicationPrincipalManagementServiceApplicationProxy)) as SPOnlineApplicationPrincipalManagementServiceApplicationProxy;
		}

		// Token: 0x04002708 RID: 9992
		[Persisted]
		private Uri m_onlineTenantUri;
	}
}
