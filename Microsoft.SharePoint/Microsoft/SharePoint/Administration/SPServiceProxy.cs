using System;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x020003A3 RID: 931
	[Guid("A0140EA1-2D63-4F20-AF0B-20AA44C6B5F2")]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public abstract class SPServiceProxy : SPPersistedUpgradableObject
	{
		// Token: 0x06002CD3 RID: 11475 RVA: 0x001F1130 File Offset: 0x001EF330
		protected SPServiceProxy()
		{
		}

		// Token: 0x06002CD4 RID: 11476 RVA: 0x001F1138 File Offset: 0x001EF338
		protected SPServiceProxy(string name, SPFarm farm)
			: base(name, farm)
		{
		}

		// Token: 0x17000C4D RID: 3149
		// (get) Token: 0x06002CD5 RID: 11477 RVA: 0x001F1142 File Offset: 0x001EF342
		public virtual SPServiceApplicationProxyCollection ApplicationProxies
		{
			get
			{
				return new SPServiceApplicationProxyCollection(this);
			}
		}

		// Token: 0x06002CD6 RID: 11478 RVA: 0x001F114C File Offset: 0x001EF34C
		public virtual SPAdministrationLink GetCreateProxyLink(Type serviceApplicationProxyType)
		{
			if (null == serviceApplicationProxyType)
			{
				throw new ArgumentNullException("serviceApplicationProxyType");
			}
			return new SPAdministrationLink("/_admin/ServiceApplicationConnect.aspx?proxyId=" + base.Id.ToString("N") + "&typeId=" + serviceApplicationProxyType.GUID.ToString("N"));
		}
	}
}
