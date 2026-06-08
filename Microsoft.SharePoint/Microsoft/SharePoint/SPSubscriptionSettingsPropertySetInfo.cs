using System;
using System.Runtime.Serialization;

namespace Microsoft.SharePoint
{
	// Token: 0x02001F12 RID: 7954
	[DataContract]
	internal sealed class SPSubscriptionSettingsPropertySetInfo
	{
		// Token: 0x06013B99 RID: 80793 RVA: 0x007A70D6 File Offset: 0x007A52D6
		internal SPSubscriptionSettingsPropertySetInfo(Guid propertySetId, long version)
		{
			this.m_PropertySetId = propertySetId;
			this.m_Version = version;
		}

		// Token: 0x17005F40 RID: 24384
		// (get) Token: 0x06013B9A RID: 80794 RVA: 0x007A70EC File Offset: 0x007A52EC
		internal Guid PropertySetId
		{
			get
			{
				return this.m_PropertySetId;
			}
		}

		// Token: 0x17005F41 RID: 24385
		// (get) Token: 0x06013B9B RID: 80795 RVA: 0x007A70F4 File Offset: 0x007A52F4
		internal long Version
		{
			get
			{
				return this.m_Version;
			}
		}

		// Token: 0x0400CED1 RID: 52945
		[DataMember]
		private Guid m_PropertySetId;

		// Token: 0x0400CED2 RID: 52946
		[DataMember]
		private long m_Version;
	}
}
