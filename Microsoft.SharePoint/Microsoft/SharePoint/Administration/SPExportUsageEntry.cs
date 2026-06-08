using System;
using System.Data;
using System.Security.Permissions;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x0200181D RID: 6173
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[Serializable]
	internal sealed class SPExportUsageEntry : SPUsageEntry, ISerializableUsageEntry
	{
		// Token: 0x0600FF0D RID: 65293 RVA: 0x00646611 File Offset: 0x00644811
		internal SPExportUsageEntry()
		{
		}

		// Token: 0x0600FF0E RID: 65294 RVA: 0x00646619 File Offset: 0x00644819
		internal static SPExportUsageEntry FromDataRecord(IDataRecord dataRecord)
		{
			return new SPExportUsageEntry(SPDiagnosticsEntry.GetKeyValuePairFromDataRecord(dataRecord));
		}

		// Token: 0x0600FF0F RID: 65295 RVA: 0x00646628 File Offset: 0x00644828
		public SPExportUsageEntry(object[] objArray)
			: base(objArray)
		{
			this.m_SiteId = (Guid)objArray[SPUsageEntry.CommonColumnCount];
			this.m_WebId = (Guid)objArray[SPUsageEntry.CommonColumnCount + 1];
			this.m_Id = (Guid)objArray[SPUsageEntry.CommonColumnCount + 2];
			this.m_Url = (string)objArray[SPUsageEntry.CommonColumnCount + 3];
			this.m_ObjectType = (string)objArray[SPUsageEntry.CommonColumnCount + 4];
			this.m_QueryCount = (short)objArray[SPUsageEntry.CommonColumnCount + 5];
			this.m_Duration = (long)objArray[SPUsageEntry.CommonColumnCount + 6];
			this.m_SqlDuration = (long)objArray[SPUsageEntry.CommonColumnCount + 7];
		}

		// Token: 0x17004E35 RID: 20021
		// (get) Token: 0x0600FF10 RID: 65296 RVA: 0x006466DA File Offset: 0x006448DA
		public override Type ParentType
		{
			get
			{
				return typeof(SPExportUsageDefinition);
			}
		}

		// Token: 0x17004E36 RID: 20022
		// (get) Token: 0x0600FF11 RID: 65297 RVA: 0x006466E6 File Offset: 0x006448E6
		// (set) Token: 0x0600FF12 RID: 65298 RVA: 0x006466EE File Offset: 0x006448EE
		public Guid SiteId
		{
			get
			{
				return this.m_SiteId;
			}
			set
			{
				this.m_SiteId = value;
			}
		}

		// Token: 0x17004E37 RID: 20023
		// (get) Token: 0x0600FF13 RID: 65299 RVA: 0x006466F7 File Offset: 0x006448F7
		// (set) Token: 0x0600FF14 RID: 65300 RVA: 0x006466FF File Offset: 0x006448FF
		public Guid WebId
		{
			get
			{
				return this.m_WebId;
			}
			set
			{
				this.m_WebId = value;
			}
		}

		// Token: 0x17004E38 RID: 20024
		// (get) Token: 0x0600FF15 RID: 65301 RVA: 0x00646708 File Offset: 0x00644908
		// (set) Token: 0x0600FF16 RID: 65302 RVA: 0x00646710 File Offset: 0x00644910
		public Guid Id
		{
			get
			{
				return this.m_Id;
			}
			set
			{
				this.m_Id = value;
			}
		}

		// Token: 0x17004E39 RID: 20025
		// (get) Token: 0x0600FF17 RID: 65303 RVA: 0x00646719 File Offset: 0x00644919
		// (set) Token: 0x0600FF18 RID: 65304 RVA: 0x00646721 File Offset: 0x00644921
		public string Url
		{
			get
			{
				return this.m_Url;
			}
			set
			{
				this.m_Url = value;
			}
		}

		// Token: 0x17004E3A RID: 20026
		// (get) Token: 0x0600FF19 RID: 65305 RVA: 0x0064672A File Offset: 0x0064492A
		// (set) Token: 0x0600FF1A RID: 65306 RVA: 0x00646732 File Offset: 0x00644932
		public string ObjectType
		{
			get
			{
				return this.m_ObjectType;
			}
			set
			{
				this.m_ObjectType = value;
			}
		}

		// Token: 0x17004E3B RID: 20027
		// (get) Token: 0x0600FF1B RID: 65307 RVA: 0x0064673B File Offset: 0x0064493B
		// (set) Token: 0x0600FF1C RID: 65308 RVA: 0x00646743 File Offset: 0x00644943
		public short QueryCount
		{
			get
			{
				return this.m_QueryCount;
			}
			set
			{
				this.m_QueryCount = value;
			}
		}

		// Token: 0x17004E3C RID: 20028
		// (get) Token: 0x0600FF1D RID: 65309 RVA: 0x0064674C File Offset: 0x0064494C
		// (set) Token: 0x0600FF1E RID: 65310 RVA: 0x00646754 File Offset: 0x00644954
		public long Duration
		{
			get
			{
				return this.m_Duration;
			}
			set
			{
				this.m_Duration = value;
			}
		}

		// Token: 0x17004E3D RID: 20029
		// (get) Token: 0x0600FF1F RID: 65311 RVA: 0x0064675D File Offset: 0x0064495D
		// (set) Token: 0x0600FF20 RID: 65312 RVA: 0x00646765 File Offset: 0x00644965
		public long SqlDuration
		{
			get
			{
				return this.m_SqlDuration;
			}
			set
			{
				this.m_SqlDuration = value;
			}
		}

		// Token: 0x0600FF21 RID: 65313 RVA: 0x00646770 File Offset: 0x00644970
		void ISerializableUsageEntry.GetObjectData(SPKeyValuePairSerializationInfo info)
		{
			info.AddValue("SiteId", this.m_SiteId);
			info.AddValue("WebId", this.m_WebId);
			info.AddValue("Id", this.m_Id);
			info.AddValue("Url", this.m_Url);
			info.AddValue("ObjectType", this.m_ObjectType);
			info.AddValue("QueryCount", this.m_QueryCount);
			info.AddValue("Duration", this.m_Duration);
			info.AddValue("SqlDuration", this.m_SqlDuration);
		}

		// Token: 0x0600FF22 RID: 65314 RVA: 0x00646824 File Offset: 0x00644A24
		internal SPExportUsageEntry(SPKeyValuePairSerializationInfo info)
			: base(info)
		{
			info.TryGetValue<Guid>("SiteId", out this.m_SiteId);
			info.TryGetValue<Guid>("WebId", out this.m_WebId);
			info.TryGetValue<Guid>("Id", out this.m_Id);
			info.TryGetValue<string>("ObjectType", out this.m_ObjectType);
			info.TryGetValue<string>("Url", out this.m_Url);
			info.TryGetValue<short>("QueryCount", out this.m_QueryCount);
			info.TryGetValue<long>("Duration", out this.m_Duration);
			info.TryGetValue<long>("SqlDuration", out this.m_SqlDuration);
		}

		// Token: 0x04009D5A RID: 40282
		private Guid m_SiteId;

		// Token: 0x04009D5B RID: 40283
		private Guid m_WebId;

		// Token: 0x04009D5C RID: 40284
		private Guid m_Id;

		// Token: 0x04009D5D RID: 40285
		private string m_Url;

		// Token: 0x04009D5E RID: 40286
		private string m_ObjectType;

		// Token: 0x04009D5F RID: 40287
		private short m_QueryCount;

		// Token: 0x04009D60 RID: 40288
		private long m_Duration;

		// Token: 0x04009D61 RID: 40289
		private long m_SqlDuration;
	}
}
