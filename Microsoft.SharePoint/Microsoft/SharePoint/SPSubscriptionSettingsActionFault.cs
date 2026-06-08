using System;
using System.Runtime.Serialization;

namespace Microsoft.SharePoint
{
	// Token: 0x02001F17 RID: 7959
	[DataContract]
	internal sealed class SPSubscriptionSettingsActionFault
	{
		// Token: 0x06013BB1 RID: 80817 RVA: 0x007A74C2 File Offset: 0x007A56C2
		internal SPSubscriptionSettingsActionFault(SPSubscriptionSettingsActionFaultType type)
			: this(type, string.Empty)
		{
		}

		// Token: 0x06013BB2 RID: 80818 RVA: 0x007A74D0 File Offset: 0x007A56D0
		internal SPSubscriptionSettingsActionFault(SPSubscriptionSettingsActionFaultType type, string message)
		{
			this.m_faultType = type;
			this.m_message = message;
		}

		// Token: 0x17005F4A RID: 24394
		// (get) Token: 0x06013BB3 RID: 80819 RVA: 0x007A74E6 File Offset: 0x007A56E6
		internal SPSubscriptionSettingsActionFaultType FaultType
		{
			get
			{
				return this.m_faultType;
			}
		}

		// Token: 0x17005F4B RID: 24395
		// (get) Token: 0x06013BB4 RID: 80820 RVA: 0x007A74EE File Offset: 0x007A56EE
		internal string Message
		{
			get
			{
				return this.m_message;
			}
		}

		// Token: 0x0400CEE3 RID: 52963
		[DataMember]
		private SPSubscriptionSettingsActionFaultType m_faultType;

		// Token: 0x0400CEE4 RID: 52964
		[DataMember]
		private string m_message;
	}
}
