using System;
using System.Data;
using System.Security.Permissions;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02001829 RID: 6185
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[Serializable]
	internal sealed class SPImportUsageEntry : SPUsageEntry, ISerializableUsageEntry
	{
		// Token: 0x0600FFA1 RID: 65441 RVA: 0x006494FD File Offset: 0x006476FD
		internal SPImportUsageEntry()
		{
		}

		// Token: 0x0600FFA2 RID: 65442 RVA: 0x00649505 File Offset: 0x00647705
		internal static SPImportUsageEntry FromDataRecord(IDataRecord dataRecord)
		{
			return new SPImportUsageEntry(SPDiagnosticsEntry.GetKeyValuePairFromDataRecord(dataRecord));
		}

		// Token: 0x0600FFA3 RID: 65443 RVA: 0x00649514 File Offset: 0x00647714
		public SPImportUsageEntry(object[] objArray)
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

		// Token: 0x17004E65 RID: 20069
		// (get) Token: 0x0600FFA4 RID: 65444 RVA: 0x006495C6 File Offset: 0x006477C6
		public override Type ParentType
		{
			get
			{
				return typeof(SPImportUsageDefinition);
			}
		}

		// Token: 0x17004E66 RID: 20070
		// (get) Token: 0x0600FFA5 RID: 65445 RVA: 0x006495D2 File Offset: 0x006477D2
		// (set) Token: 0x0600FFA6 RID: 65446 RVA: 0x006495DA File Offset: 0x006477DA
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

		// Token: 0x17004E67 RID: 20071
		// (get) Token: 0x0600FFA7 RID: 65447 RVA: 0x006495E3 File Offset: 0x006477E3
		// (set) Token: 0x0600FFA8 RID: 65448 RVA: 0x006495EB File Offset: 0x006477EB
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

		// Token: 0x17004E68 RID: 20072
		// (get) Token: 0x0600FFA9 RID: 65449 RVA: 0x006495F4 File Offset: 0x006477F4
		// (set) Token: 0x0600FFAA RID: 65450 RVA: 0x006495FC File Offset: 0x006477FC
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

		// Token: 0x17004E69 RID: 20073
		// (get) Token: 0x0600FFAB RID: 65451 RVA: 0x00649605 File Offset: 0x00647805
		// (set) Token: 0x0600FFAC RID: 65452 RVA: 0x0064960D File Offset: 0x0064780D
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

		// Token: 0x17004E6A RID: 20074
		// (get) Token: 0x0600FFAD RID: 65453 RVA: 0x00649616 File Offset: 0x00647816
		// (set) Token: 0x0600FFAE RID: 65454 RVA: 0x0064961E File Offset: 0x0064781E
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

		// Token: 0x17004E6B RID: 20075
		// (get) Token: 0x0600FFAF RID: 65455 RVA: 0x00649627 File Offset: 0x00647827
		// (set) Token: 0x0600FFB0 RID: 65456 RVA: 0x0064962F File Offset: 0x0064782F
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

		// Token: 0x17004E6C RID: 20076
		// (get) Token: 0x0600FFB1 RID: 65457 RVA: 0x00649638 File Offset: 0x00647838
		// (set) Token: 0x0600FFB2 RID: 65458 RVA: 0x00649640 File Offset: 0x00647840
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

		// Token: 0x17004E6D RID: 20077
		// (get) Token: 0x0600FFB3 RID: 65459 RVA: 0x00649649 File Offset: 0x00647849
		// (set) Token: 0x0600FFB4 RID: 65460 RVA: 0x00649651 File Offset: 0x00647851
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

		// Token: 0x0600FFB5 RID: 65461 RVA: 0x0064965C File Offset: 0x0064785C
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

		// Token: 0x0600FFB6 RID: 65462 RVA: 0x00649710 File Offset: 0x00647910
		internal SPImportUsageEntry(SPKeyValuePairSerializationInfo info)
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

		// Token: 0x04009D9A RID: 40346
		private Guid m_SiteId;

		// Token: 0x04009D9B RID: 40347
		private Guid m_WebId;

		// Token: 0x04009D9C RID: 40348
		private Guid m_Id;

		// Token: 0x04009D9D RID: 40349
		private string m_Url;

		// Token: 0x04009D9E RID: 40350
		private string m_ObjectType;

		// Token: 0x04009D9F RID: 40351
		private short m_QueryCount;

		// Token: 0x04009DA0 RID: 40352
		private long m_Duration;

		// Token: 0x04009DA1 RID: 40353
		private long m_SqlDuration;
	}
}
