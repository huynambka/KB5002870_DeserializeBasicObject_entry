using System;
using Cil;
using Cil.Events.Internal;
using Cil.Events.SharepointOnline;

namespace Microsoft.SharePoint.ApplicationServices
{
	// Token: 0x02001015 RID: 4117
	internal class OAuthMetricsEvent : global::Cil.Events.SharepointOnline.IncomingRequestQosEvent, IMetricEvent
	{
		// Token: 0x170032A3 RID: 12963
		// (get) Token: 0x0600A6C0 RID: 42688 RVA: 0x0043A5A4 File Offset: 0x004387A4
		// (set) Token: 0x0600A6C1 RID: 42689 RVA: 0x0043A5AC File Offset: 0x004387AC
		[LoggingField(FieldType = FieldType.Dimension)]
		public SPIncomingOAuthIdentityType IdentityType
		{
			get
			{
				return this.identityType;
			}
			set
			{
				this.identityType = value;
			}
		}

		// Token: 0x170032A4 RID: 12964
		// (get) Token: 0x0600A6C2 RID: 42690 RVA: 0x0043A5B5 File Offset: 0x004387B5
		// (set) Token: 0x0600A6C3 RID: 42691 RVA: 0x0043A5BD File Offset: 0x004387BD
		[LoggingField(FieldType = FieldType.Dimension)]
		public ClientName ClientName
		{
			get
			{
				return this.clientName;
			}
			set
			{
				this.clientName = value;
			}
		}

		// Token: 0x04006031 RID: 24625
		private SPIncomingOAuthIdentityType identityType;

		// Token: 0x04006032 RID: 24626
		private ClientName clientName;
	}
}
