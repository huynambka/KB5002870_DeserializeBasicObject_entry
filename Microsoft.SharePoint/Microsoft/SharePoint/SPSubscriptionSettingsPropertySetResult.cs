using System;
using System.Runtime.Serialization;

namespace Microsoft.SharePoint
{
	// Token: 0x02001F14 RID: 7956
	[DataContract]
	internal sealed class SPSubscriptionSettingsPropertySetResult
	{
		// Token: 0x06013BA1 RID: 80801 RVA: 0x007A714A File Offset: 0x007A534A
		internal SPSubscriptionSettingsPropertySetResult()
			: this(false, Guid.Empty, 0L, null)
		{
		}

		// Token: 0x06013BA2 RID: 80802 RVA: 0x007A715B File Offset: 0x007A535B
		internal SPSubscriptionSettingsPropertySetResult(bool exists, Guid propertySetId, long version, string xml)
		{
			this.m_Exists = exists;
			this.m_PropertySetId = propertySetId;
			this.m_Version = version;
			this.m_Xml = xml;
		}

		// Token: 0x17005F44 RID: 24388
		// (get) Token: 0x06013BA3 RID: 80803 RVA: 0x007A7180 File Offset: 0x007A5380
		internal bool Exists
		{
			get
			{
				return this.m_Exists;
			}
		}

		// Token: 0x17005F45 RID: 24389
		// (get) Token: 0x06013BA4 RID: 80804 RVA: 0x007A7188 File Offset: 0x007A5388
		internal Guid PropertySetId
		{
			get
			{
				return this.m_PropertySetId;
			}
		}

		// Token: 0x17005F46 RID: 24390
		// (get) Token: 0x06013BA5 RID: 80805 RVA: 0x007A7190 File Offset: 0x007A5390
		internal long Version
		{
			get
			{
				return this.m_Version;
			}
		}

		// Token: 0x17005F47 RID: 24391
		// (get) Token: 0x06013BA6 RID: 80806 RVA: 0x007A7198 File Offset: 0x007A5398
		internal string Xml
		{
			get
			{
				return this.m_Xml;
			}
		}

		// Token: 0x0400CED5 RID: 52949
		[DataMember]
		private bool m_Exists;

		// Token: 0x0400CED6 RID: 52950
		[DataMember]
		private Guid m_PropertySetId;

		// Token: 0x0400CED7 RID: 52951
		[DataMember]
		private long m_Version;

		// Token: 0x0400CED8 RID: 52952
		[DataMember]
		private string m_Xml;
	}
}
