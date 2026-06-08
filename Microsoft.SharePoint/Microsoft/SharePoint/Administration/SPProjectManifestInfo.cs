using System;
using System.Runtime.Serialization;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x0200093B RID: 2363
	[DataContract]
	internal sealed class SPProjectManifestInfo : SPAutoSerializingObject
	{
		// Token: 0x17001BC0 RID: 7104
		// (get) Token: 0x06006236 RID: 25142 RVA: 0x002E462E File Offset: 0x002E282E
		// (set) Token: 0x06006237 RID: 25143 RVA: 0x002E4636 File Offset: 0x002E2836
		[DataMember]
		internal SPManifestInfo Dogfood
		{
			get
			{
				return this.m_Dogfood;
			}
			set
			{
				this.m_Dogfood = value;
			}
		}

		// Token: 0x17001BC1 RID: 7105
		// (get) Token: 0x06006238 RID: 25144 RVA: 0x002E463F File Offset: 0x002E283F
		// (set) Token: 0x06006239 RID: 25145 RVA: 0x002E4647 File Offset: 0x002E2847
		[DataMember]
		internal SPManifestInfo NewProductionManifest
		{
			get
			{
				return this.m_NewProductionManifest;
			}
			set
			{
				this.m_NewProductionManifest = value;
			}
		}

		// Token: 0x17001BC2 RID: 7106
		// (get) Token: 0x0600623A RID: 25146 RVA: 0x002E4650 File Offset: 0x002E2850
		// (set) Token: 0x0600623B RID: 25147 RVA: 0x002E4658 File Offset: 0x002E2858
		[DataMember]
		internal SPManifestInfo OldProductionManifest
		{
			get
			{
				return this.m_OldProductionManifest;
			}
			set
			{
				this.m_OldProductionManifest = value;
			}
		}

		// Token: 0x04003A95 RID: 14997
		[Persisted]
		private SPManifestInfo m_Dogfood;

		// Token: 0x04003A96 RID: 14998
		[Persisted]
		private SPManifestInfo m_NewProductionManifest;

		// Token: 0x04003A97 RID: 14999
		[Persisted]
		private SPManifestInfo m_OldProductionManifest;
	}
}
