using System;
using System.Configuration;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000B2B RID: 2859
	internal sealed class SPChannelInvokeSettings
	{
		// Token: 0x06007A6A RID: 31338 RVA: 0x00386CB0 File Offset: 0x00384EB0
		internal SPChannelInvokeSettings(Configuration clientConfiguration, SPServiceLoadBalancer serviceLoadBalancer)
		{
			if (clientConfiguration == null)
			{
				throw new ArgumentNullException("clientConfiguration");
			}
			if (serviceLoadBalancer == null)
			{
				throw new ArgumentNullException("serviceLoadBalancer");
			}
			this.ClientConfiguration = clientConfiguration;
			this.ServiceLoadBalancer = serviceLoadBalancer;
			this.EndpointAddressModifier = (Uri eam) => eam;
			this.RequireDelegation = true;
		}

		// Token: 0x1700239E RID: 9118
		// (get) Token: 0x06007A6B RID: 31339 RVA: 0x00386D17 File Offset: 0x00384F17
		// (set) Token: 0x06007A6C RID: 31340 RVA: 0x00386D1F File Offset: 0x00384F1F
		internal Configuration ClientConfiguration { get; set; }

		// Token: 0x1700239F RID: 9119
		// (get) Token: 0x06007A6D RID: 31341 RVA: 0x00386D28 File Offset: 0x00384F28
		// (set) Token: 0x06007A6E RID: 31342 RVA: 0x00386D30 File Offset: 0x00384F30
		internal Func<Uri, Uri> EndpointAddressModifier { get; set; }

		// Token: 0x170023A0 RID: 9120
		// (get) Token: 0x06007A6F RID: 31343 RVA: 0x00386D39 File Offset: 0x00384F39
		// (set) Token: 0x06007A70 RID: 31344 RVA: 0x00386D41 File Offset: 0x00384F41
		internal SPServiceLoadBalancer ServiceLoadBalancer { get; set; }

		// Token: 0x170023A1 RID: 9121
		// (get) Token: 0x06007A71 RID: 31345 RVA: 0x00386D4A File Offset: 0x00384F4A
		// (set) Token: 0x06007A72 RID: 31346 RVA: 0x00386D52 File Offset: 0x00384F52
		internal bool RequireDelegation { get; set; }

		// Token: 0x06007A73 RID: 31347 RVA: 0x00386D5B File Offset: 0x00384F5B
		internal SPChannelInvokeSettings ShallowCopy()
		{
			return (SPChannelInvokeSettings)base.MemberwiseClone();
		}
	}
}
