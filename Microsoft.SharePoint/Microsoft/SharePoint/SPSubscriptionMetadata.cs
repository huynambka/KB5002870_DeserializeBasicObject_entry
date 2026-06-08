using System;
using System.Runtime.Serialization;

namespace Microsoft.SharePoint
{
	// Token: 0x02001F13 RID: 7955
	[DataContract]
	internal sealed class SPSubscriptionMetadata
	{
		// Token: 0x06013B9C RID: 80796 RVA: 0x007A70FC File Offset: 0x007A52FC
		internal SPSubscriptionMetadata()
		{
		}

		// Token: 0x06013B9D RID: 80797 RVA: 0x007A7104 File Offset: 0x007A5304
		internal SPSubscriptionMetadata(SPSiteSubscriptionMetadata metadata)
		{
			this.m_name = metadata.Name;
			this.m_subscriptionId = metadata.SubscriptionId;
		}

		// Token: 0x06013B9E RID: 80798 RVA: 0x007A7124 File Offset: 0x007A5324
		internal SPSubscriptionMetadata(string name, Guid subscriptionId)
		{
			this.m_name = name;
			this.m_subscriptionId = subscriptionId;
		}

		// Token: 0x17005F42 RID: 24386
		// (get) Token: 0x06013B9F RID: 80799 RVA: 0x007A713A File Offset: 0x007A533A
		internal string Name
		{
			get
			{
				return this.m_name;
			}
		}

		// Token: 0x17005F43 RID: 24387
		// (get) Token: 0x06013BA0 RID: 80800 RVA: 0x007A7142 File Offset: 0x007A5342
		internal Guid SubscriptionId
		{
			get
			{
				return this.m_subscriptionId;
			}
		}

		// Token: 0x0400CED3 RID: 52947
		[DataMember]
		private string m_name;

		// Token: 0x0400CED4 RID: 52948
		[DataMember]
		private Guid m_subscriptionId;
	}
}
