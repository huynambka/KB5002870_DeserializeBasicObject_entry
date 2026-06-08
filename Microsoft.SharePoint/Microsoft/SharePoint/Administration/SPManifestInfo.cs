using System;
using System.Globalization;
using System.Runtime.Serialization;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x0200093C RID: 2364
	[DataContract]
	internal sealed class SPManifestInfo : SPAutoSerializingObject
	{
		// Token: 0x17001BC3 RID: 7107
		// (get) Token: 0x0600623D RID: 25149 RVA: 0x002E4669 File Offset: 0x002E2869
		// (set) Token: 0x0600623E RID: 25150 RVA: 0x002E4671 File Offset: 0x002E2871
		[DataMember]
		internal Guid ManifestId
		{
			get
			{
				return this.m_ManifestId;
			}
			set
			{
				this.m_ManifestId = value;
			}
		}

		// Token: 0x17001BC4 RID: 7108
		// (get) Token: 0x0600623F RID: 25151 RVA: 0x002E467A File Offset: 0x002E287A
		// (set) Token: 0x06006240 RID: 25152 RVA: 0x002E4682 File Offset: 0x002E2882
		[DataMember]
		internal string Project
		{
			get
			{
				return this.m_Project;
			}
			set
			{
				this.m_Project = value;
			}
		}

		// Token: 0x17001BC5 RID: 7109
		// (get) Token: 0x06006241 RID: 25153 RVA: 0x002E468B File Offset: 0x002E288B
		// (set) Token: 0x06006242 RID: 25154 RVA: 0x002E4693 File Offset: 0x002E2893
		[DataMember]
		internal bool IsLive
		{
			get
			{
				return this.m_IsLive;
			}
			set
			{
				this.m_IsLive = value;
			}
		}

		// Token: 0x17001BC6 RID: 7110
		// (get) Token: 0x06006243 RID: 25155 RVA: 0x002E469C File Offset: 0x002E289C
		// (set) Token: 0x06006244 RID: 25156 RVA: 0x002E46A4 File Offset: 0x002E28A4
		[DataMember]
		internal bool IsDogfood
		{
			get
			{
				return this.m_IsDogfood;
			}
			set
			{
				this.m_IsDogfood = value;
			}
		}

		// Token: 0x17001BC7 RID: 7111
		// (get) Token: 0x06006245 RID: 25157 RVA: 0x002E46AD File Offset: 0x002E28AD
		// (set) Token: 0x06006246 RID: 25158 RVA: 0x002E46B5 File Offset: 0x002E28B5
		[DataMember]
		internal int EntryState
		{
			get
			{
				return this.m_EntryState;
			}
			set
			{
				this.m_EntryState = value;
			}
		}

		// Token: 0x17001BC8 RID: 7112
		// (get) Token: 0x06006247 RID: 25159 RVA: 0x002E46BE File Offset: 0x002E28BE
		// (set) Token: 0x06006248 RID: 25160 RVA: 0x002E46C6 File Offset: 0x002E28C6
		[DataMember]
		internal string Data
		{
			get
			{
				return this.m_Data;
			}
			set
			{
				this.m_Data = value;
			}
		}

		// Token: 0x17001BC9 RID: 7113
		// (get) Token: 0x06006249 RID: 25161 RVA: 0x002E46CF File Offset: 0x002E28CF
		// (set) Token: 0x0600624A RID: 25162 RVA: 0x002E46D7 File Offset: 0x002E28D7
		[DataMember]
		internal int DeploymentPercentage
		{
			get
			{
				return this.m_DeploymentPercentage;
			}
			set
			{
				this.m_DeploymentPercentage = value;
			}
		}

		// Token: 0x17001BCA RID: 7114
		// (get) Token: 0x0600624B RID: 25163 RVA: 0x002E46E0 File Offset: 0x002E28E0
		// (set) Token: 0x0600624C RID: 25164 RVA: 0x002E46F3 File Offset: 0x002E28F3
		[DataMember(Name = "CreateDate")]
		internal string CreateDateString
		{
			get
			{
				return this.m_CreateDate.ToString();
			}
			set
			{
				if (!string.IsNullOrEmpty(value))
				{
					this.m_CreateDate = DateTime.Parse(value, CultureInfo.InvariantCulture);
				}
			}
		}

		// Token: 0x17001BCB RID: 7115
		// (get) Token: 0x0600624D RID: 25165 RVA: 0x002E470E File Offset: 0x002E290E
		// (set) Token: 0x0600624E RID: 25166 RVA: 0x002E4716 File Offset: 0x002E2916
		internal DateTime CreateDate
		{
			get
			{
				return this.m_CreateDate;
			}
			set
			{
				this.m_CreateDate = value;
			}
		}

		// Token: 0x17001BCC RID: 7116
		// (get) Token: 0x0600624F RID: 25167 RVA: 0x002E471F File Offset: 0x002E291F
		// (set) Token: 0x06006250 RID: 25168 RVA: 0x002E4727 File Offset: 0x002E2927
		[DataMember]
		internal string RowKey
		{
			get
			{
				return this.m_RowKey;
			}
			set
			{
				this.m_RowKey = value;
			}
		}

		// Token: 0x17001BCD RID: 7117
		// (get) Token: 0x06006251 RID: 25169 RVA: 0x002E4730 File Offset: 0x002E2930
		// (set) Token: 0x06006252 RID: 25170 RVA: 0x002E4738 File Offset: 0x002E2938
		[DataMember]
		internal ManifestType Type
		{
			get
			{
				return this.m_Type;
			}
			set
			{
				this.m_Type = value;
			}
		}

		// Token: 0x04003A98 RID: 15000
		[Persisted]
		private Guid m_ManifestId;

		// Token: 0x04003A99 RID: 15001
		[Persisted]
		private string m_Project;

		// Token: 0x04003A9A RID: 15002
		[Persisted]
		private bool m_IsLive;

		// Token: 0x04003A9B RID: 15003
		[Persisted]
		private bool m_IsDogfood;

		// Token: 0x04003A9C RID: 15004
		[Persisted]
		private int m_EntryState;

		// Token: 0x04003A9D RID: 15005
		[Persisted]
		private string m_Data;

		// Token: 0x04003A9E RID: 15006
		[Persisted]
		private int m_DeploymentPercentage;

		// Token: 0x04003A9F RID: 15007
		[Persisted]
		private DateTime m_CreateDate;

		// Token: 0x04003AA0 RID: 15008
		[Persisted]
		private string m_RowKey;

		// Token: 0x04003AA1 RID: 15009
		[Persisted]
		private ManifestType m_Type;
	}
}
