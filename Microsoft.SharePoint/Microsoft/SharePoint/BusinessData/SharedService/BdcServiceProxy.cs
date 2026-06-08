using System;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using Microsoft.BusinessData;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.BusinessData.SharedService
{
	// Token: 0x0200387D RID: 14461
	[Guid("828604BF-9183-475e-AAAD-01EB8D39E775")]
	[SupportedServiceApplication("8801A560-B15B-41e5-A661-E1AC85BDAD9E", "1.0.0.0", typeof(BdcServiceApplicationProxy))]
	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public sealed class BdcServiceProxy : SPIisWebServiceProxy, IServiceProxyAdministration
	{
		// Token: 0x06021700 RID: 136960 RVA: 0x00BA21B2 File Offset: 0x00BA03B2
		public BdcServiceProxy()
		{
		}

		// Token: 0x06021701 RID: 136961 RVA: 0x00BA21BA File Offset: 0x00BA03BA
		internal BdcServiceProxy(SPFarm farm)
			: base(farm)
		{
		}

		// Token: 0x06021702 RID: 136962 RVA: 0x00BA21C3 File Offset: 0x00BA03C3
		internal BdcServiceProxy(string name, SPFarm farm)
			: base(farm)
		{
			this.Name = name;
		}

		// Token: 0x06021703 RID: 136963 RVA: 0x00BA21D3 File Offset: 0x00BA03D3
		protected override void OnDeserialization()
		{
			base.OnDeserialization();
			PersistedLoadControllerThrottleData.EnsureDefaultThrottleData(base.Farm);
		}

		// Token: 0x06021704 RID: 136964 RVA: 0x00BA21E8 File Offset: 0x00BA03E8
		public Type[] GetProxyTypes()
		{
			return new Type[] { typeof(BdcServiceApplicationProxy) };
		}

		// Token: 0x06021705 RID: 136965 RVA: 0x00BA220A File Offset: 0x00BA040A
		public SPPersistedTypeDescription GetProxyTypeDescription(Type serviceApplicationProxyType)
		{
			return new SPPersistedTypeDescription(Resources.ResourceManager.GetString("ApplicationRegistry_BdcServiceProxy_TypeName"), Resources.ResourceManager.GetString("ApplicationRegistry_BdcServiceProxy_TypeDescription"));
		}

		// Token: 0x06021706 RID: 136966 RVA: 0x00BA222F File Offset: 0x00BA042F
		public SPServiceApplicationProxy CreateProxy(Type serviceApplicationProxyType, string name, Uri serviceApplicationUri, SPServiceProvisioningContext provisioningContext)
		{
			if (serviceApplicationProxyType != typeof(BdcServiceApplicationProxy))
			{
				throw new NotSupportedException();
			}
			return new BdcServiceApplicationProxy(name, this, serviceApplicationUri, SPPartitionOptions.UnPartitioned);
		}

		// Token: 0x1700A87E RID: 43134
		// (get) Token: 0x06021707 RID: 136967 RVA: 0x00BA2252 File Offset: 0x00BA0452
		public override string TypeName
		{
			get
			{
				return Resources.ResourceManager.GetString("ApplicationRegistry_BdcServiceProxy_TypeName");
			}
		}
	}
}
