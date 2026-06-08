using System;
using System.Runtime.Serialization;

namespace Microsoft.SharePoint
{
	// Token: 0x02001F11 RID: 7953
	[DataContract]
	internal sealed class SPSubscriptionSettingsPropertySet
	{
		// Token: 0x06013B94 RID: 80788 RVA: 0x007A7091 File Offset: 0x007A5291
		internal SPSubscriptionSettingsPropertySet(Guid propertySetId, Guid typeId, long version, string xml)
		{
			this.m_PropertySetId = propertySetId;
			this.m_TypeId = typeId;
			this.m_Version = version;
			this.m_Xml = xml;
		}

		// Token: 0x17005F3C RID: 24380
		// (get) Token: 0x06013B95 RID: 80789 RVA: 0x007A70B6 File Offset: 0x007A52B6
		internal Guid PropertySetId
		{
			get
			{
				return this.m_PropertySetId;
			}
		}

		// Token: 0x17005F3D RID: 24381
		// (get) Token: 0x06013B96 RID: 80790 RVA: 0x007A70BE File Offset: 0x007A52BE
		internal Guid TypeId
		{
			get
			{
				return this.m_TypeId;
			}
		}

		// Token: 0x17005F3E RID: 24382
		// (get) Token: 0x06013B97 RID: 80791 RVA: 0x007A70C6 File Offset: 0x007A52C6
		internal long Version
		{
			get
			{
				return this.m_Version;
			}
		}

		// Token: 0x17005F3F RID: 24383
		// (get) Token: 0x06013B98 RID: 80792 RVA: 0x007A70CE File Offset: 0x007A52CE
		internal string Xml
		{
			get
			{
				return this.m_Xml;
			}
		}

		// Token: 0x0400CECD RID: 52941
		[DataMember]
		private Guid m_PropertySetId;

		// Token: 0x0400CECE RID: 52942
		[DataMember]
		private Guid m_TypeId;

		// Token: 0x0400CECF RID: 52943
		[DataMember]
		private long m_Version;

		// Token: 0x0400CED0 RID: 52944
		[DataMember]
		private string m_Xml;
	}
}
