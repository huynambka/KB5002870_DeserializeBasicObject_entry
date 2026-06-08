using System;
using System.ComponentModel;
using System.Globalization;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.AppManagement
{
	// Token: 0x020038A7 RID: 14503
	[SupportedServiceApplication("149836e0-c362-442f-810e-76e7c463ada9", "1.0.0.0", typeof(AppManagementServiceApplicationProxy))]
	[Guid("6b1a615a-5131-4f24-8324-a5ccbefaa112")]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	internal class AppManagementServiceProxy : SPIisWebServiceProxy, IServiceProxyAdministration
	{
		// Token: 0x060219AF RID: 137647 RVA: 0x00BBA260 File Offset: 0x00BB8460
		[EditorBrowsable(EditorBrowsableState.Never)]
		public AppManagementServiceProxy()
		{
		}

		// Token: 0x060219B0 RID: 137648 RVA: 0x00BBA268 File Offset: 0x00BB8468
		internal AppManagementServiceProxy(SPFarm farm)
			: base(farm)
		{
		}

		// Token: 0x060219B1 RID: 137649 RVA: 0x00BBA271 File Offset: 0x00BB8471
		internal AppManagementServiceProxy(string name, SPFarm farm)
			: base(farm)
		{
			this.Name = name;
		}

		// Token: 0x060219B2 RID: 137650 RVA: 0x00BBA284 File Offset: 0x00BB8484
		public Type[] GetProxyTypes()
		{
			return new Type[] { typeof(AppManagementServiceApplicationProxy) };
		}

		// Token: 0x060219B3 RID: 137651 RVA: 0x00BBA2A6 File Offset: 0x00BB84A6
		public SPPersistedTypeDescription GetProxyTypeDescription(Type serviceApplicationProxyType)
		{
			return new SPPersistedTypeDescription(SPResource.GetString(CultureInfo.CurrentUICulture, "AppManagementServiceProxyTypeName", new object[0]), SPResource.GetString(CultureInfo.CurrentUICulture, "AppManagementServiceProxyTypeDescription", new object[0]));
		}

		// Token: 0x060219B4 RID: 137652 RVA: 0x00BBA2D7 File Offset: 0x00BB84D7
		public SPServiceApplicationProxy CreateProxy(Type serviceApplicationProxyType, string name, Uri serviceApplicationUri, SPServiceProvisioningContext provisioningContext)
		{
			if (serviceApplicationProxyType != typeof(AppManagementServiceApplicationProxy))
			{
				throw new NotSupportedException();
			}
			return new AppManagementServiceApplicationProxy(name, this, serviceApplicationUri, SPPartitionOptions.UniquePartitionPerSubscription);
		}

		// Token: 0x1700A8DC RID: 43228
		// (get) Token: 0x060219B5 RID: 137653 RVA: 0x00BBA2FA File Offset: 0x00BB84FA
		public override string TypeName
		{
			get
			{
				return SPResource.GetString(CultureInfo.CurrentUICulture, "AppManagementServiceProxyTypeName", new object[0]);
			}
		}
	}
}
