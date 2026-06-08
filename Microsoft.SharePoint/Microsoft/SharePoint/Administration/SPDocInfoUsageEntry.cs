using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000BD1 RID: 3025
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[Serializable]
	internal sealed class SPDocInfoUsageEntry : SPUsageEntry, ISerializableUsageEntry
	{
		// Token: 0x060080D8 RID: 32984 RVA: 0x003A27D8 File Offset: 0x003A09D8
		internal SPDocInfoUsageEntry()
		{
		}

		// Token: 0x060080D9 RID: 32985 RVA: 0x003A27E0 File Offset: 0x003A09E0
		internal SPDocInfoUsageEntry(SPKeyValuePairSerializationInfo info)
			: base(info)
		{
			info.TryGetValue<Guid>("DocumentId", out this.m_DocumentId);
			info.TryGetValue<Guid>("SiteId", out this.m_SiteId);
			info.TryGetValue<Guid>("WebId", out this.m_WebId);
			info.TryGetValue<Guid?>("ListId", out this.m_ListId);
			info.TryGetValue<byte>("Type", out this.m_Type);
			info.TryGetValue<long?>("Size", out this.m_Size);
			info.TryGetValue<string>("DirName", out this.m_DirName);
			info.TryGetValue<string>("Extension", out this.m_Extension);
			info.TryGetValue<DateTime>("TimeCreated", out this.m_TimeCreated);
			info.TryGetValue<DateTime>("TimeLastModified", out this.m_TimeLastModified);
			info.TryGetValue<Guid>("ScopeId", out this.m_ScopeId);
			info.TryGetValue<bool>("IsCurrentVersion", out this.m_IsCurrentVersion);
			info.TryGetValue<int>("IsCheckedoutToLocal", out this.m_IsCheckedoutToLocal);
			info.TryGetValue<int>("SampleType", out this.m_SampleType);
			info.TryGetValue<double>("SamplePercentage", out this.m_SamplePercentage);
			info.TryGetValue<int>("SharedPrincipalCount", out this.m_SharedPrincipalCount);
			info.TryGetValue<Guid>("ContentDBId", out this.m_ContentDBId);
			info.TryGetValue<int>("MajorVersion", out this.m_MajorVersion);
			info.TryGetValue<int>("MinorVersion", out this.m_MinorVersion);
		}

		// Token: 0x060080DA RID: 32986 RVA: 0x003A294C File Offset: 0x003A0B4C
		public SPDocInfoUsageEntry(object[] value)
			: base(value)
		{
			this.m_DocumentId = (Guid)value[SPUsageEntry.CommonColumnCount];
			this.m_SiteId = (Guid)value[SPUsageEntry.CommonColumnCount + 1];
			this.m_WebId = (Guid)value[SPUsageEntry.CommonColumnCount + 2];
			this.m_ListId = (Guid?)value[SPUsageEntry.CommonColumnCount + 3];
			this.m_Type = (byte)value[SPUsageEntry.CommonColumnCount + 4];
			this.m_Size = (long?)value[SPUsageEntry.CommonColumnCount + 5];
			this.m_DirName = (string)value[SPUsageEntry.CommonColumnCount + 6];
			this.m_Extension = (string)value[SPUsageEntry.CommonColumnCount + 7];
			this.m_TimeCreated = (DateTime)value[SPUsageEntry.CommonColumnCount + 8];
			this.m_TimeLastModified = (DateTime)value[SPUsageEntry.CommonColumnCount + 9];
			this.m_ScopeId = (Guid)value[SPUsageEntry.CommonColumnCount + 10];
			this.m_IsCurrentVersion = (bool)value[SPUsageEntry.CommonColumnCount + 11];
			this.m_IsCheckedoutToLocal = (int)value[SPUsageEntry.CommonColumnCount + 12];
			this.m_SampleType = (int)value[SPUsageEntry.CommonColumnCount + 13];
			this.m_SamplePercentage = (double)value[SPUsageEntry.CommonColumnCount + 14];
			this.m_SharedPrincipalCount = (int)value[SPUsageEntry.CommonColumnCount + 15];
			this.m_ContentDBId = (Guid)value[SPUsageEntry.CommonColumnCount + 16];
			this.m_MajorVersion = (int)value[SPUsageEntry.CommonColumnCount + 17];
			this.m_MinorVersion = (int)value[SPUsageEntry.CommonColumnCount + 18];
		}

		// Token: 0x170025DE RID: 9694
		// (get) Token: 0x060080DB RID: 32987 RVA: 0x003A2AE4 File Offset: 0x003A0CE4
		public override Type ParentType
		{
			get
			{
				return typeof(SPDocInfoUsageDefinition);
			}
		}

		// Token: 0x170025DF RID: 9695
		// (get) Token: 0x060080DC RID: 32988 RVA: 0x003A2AF0 File Offset: 0x003A0CF0
		// (set) Token: 0x060080DD RID: 32989 RVA: 0x003A2AF8 File Offset: 0x003A0CF8
		public Guid DocumentId
		{
			get
			{
				return this.m_DocumentId;
			}
			set
			{
				this.m_DocumentId = value;
			}
		}

		// Token: 0x170025E0 RID: 9696
		// (get) Token: 0x060080DE RID: 32990 RVA: 0x003A2B01 File Offset: 0x003A0D01
		// (set) Token: 0x060080DF RID: 32991 RVA: 0x003A2B09 File Offset: 0x003A0D09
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

		// Token: 0x170025E1 RID: 9697
		// (get) Token: 0x060080E0 RID: 32992 RVA: 0x003A2B12 File Offset: 0x003A0D12
		// (set) Token: 0x060080E1 RID: 32993 RVA: 0x003A2B1A File Offset: 0x003A0D1A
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

		// Token: 0x170025E2 RID: 9698
		// (get) Token: 0x060080E2 RID: 32994 RVA: 0x003A2B23 File Offset: 0x003A0D23
		// (set) Token: 0x060080E3 RID: 32995 RVA: 0x003A2B2B File Offset: 0x003A0D2B
		public Guid? ListId
		{
			get
			{
				return this.m_ListId;
			}
			set
			{
				this.m_ListId = value;
			}
		}

		// Token: 0x170025E3 RID: 9699
		// (get) Token: 0x060080E4 RID: 32996 RVA: 0x003A2B34 File Offset: 0x003A0D34
		// (set) Token: 0x060080E5 RID: 32997 RVA: 0x003A2B3C File Offset: 0x003A0D3C
		public byte ObjectType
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

		// Token: 0x170025E4 RID: 9700
		// (get) Token: 0x060080E6 RID: 32998 RVA: 0x003A2B45 File Offset: 0x003A0D45
		// (set) Token: 0x060080E7 RID: 32999 RVA: 0x003A2B4D File Offset: 0x003A0D4D
		public long? Size
		{
			get
			{
				return this.m_Size;
			}
			set
			{
				this.m_Size = value;
			}
		}

		// Token: 0x170025E5 RID: 9701
		// (get) Token: 0x060080E8 RID: 33000 RVA: 0x003A2B56 File Offset: 0x003A0D56
		// (set) Token: 0x060080E9 RID: 33001 RVA: 0x003A2B5E File Offset: 0x003A0D5E
		public string DirName
		{
			get
			{
				return this.m_DirName;
			}
			set
			{
				this.m_DirName = value;
			}
		}

		// Token: 0x170025E6 RID: 9702
		// (get) Token: 0x060080EA RID: 33002 RVA: 0x003A2B67 File Offset: 0x003A0D67
		// (set) Token: 0x060080EB RID: 33003 RVA: 0x003A2B6F File Offset: 0x003A0D6F
		public string Extension
		{
			get
			{
				return this.m_Extension;
			}
			set
			{
				this.m_Extension = value;
			}
		}

		// Token: 0x170025E7 RID: 9703
		// (get) Token: 0x060080EC RID: 33004 RVA: 0x003A2B78 File Offset: 0x003A0D78
		// (set) Token: 0x060080ED RID: 33005 RVA: 0x003A2B80 File Offset: 0x003A0D80
		public DateTime TimeCreated
		{
			get
			{
				return this.m_TimeCreated;
			}
			set
			{
				this.m_TimeCreated = value;
			}
		}

		// Token: 0x170025E8 RID: 9704
		// (get) Token: 0x060080EE RID: 33006 RVA: 0x003A2B89 File Offset: 0x003A0D89
		// (set) Token: 0x060080EF RID: 33007 RVA: 0x003A2B91 File Offset: 0x003A0D91
		public DateTime TimeLastModified
		{
			get
			{
				return this.m_TimeLastModified;
			}
			set
			{
				this.m_TimeLastModified = value;
			}
		}

		// Token: 0x170025E9 RID: 9705
		// (get) Token: 0x060080F0 RID: 33008 RVA: 0x003A2B9A File Offset: 0x003A0D9A
		// (set) Token: 0x060080F1 RID: 33009 RVA: 0x003A2BA2 File Offset: 0x003A0DA2
		public Guid ScopeId
		{
			get
			{
				return this.m_ScopeId;
			}
			set
			{
				this.m_ScopeId = value;
			}
		}

		// Token: 0x170025EA RID: 9706
		// (get) Token: 0x060080F2 RID: 33010 RVA: 0x003A2BAB File Offset: 0x003A0DAB
		// (set) Token: 0x060080F3 RID: 33011 RVA: 0x003A2BB3 File Offset: 0x003A0DB3
		public bool IsCurrentVersion
		{
			get
			{
				return this.m_IsCurrentVersion;
			}
			set
			{
				this.m_IsCurrentVersion = value;
			}
		}

		// Token: 0x170025EB RID: 9707
		// (get) Token: 0x060080F4 RID: 33012 RVA: 0x003A2BBC File Offset: 0x003A0DBC
		// (set) Token: 0x060080F5 RID: 33013 RVA: 0x003A2BC4 File Offset: 0x003A0DC4
		public int IsCheckedoutToLocal
		{
			get
			{
				return this.m_IsCheckedoutToLocal;
			}
			set
			{
				this.m_IsCheckedoutToLocal = value;
			}
		}

		// Token: 0x170025EC RID: 9708
		// (get) Token: 0x060080F6 RID: 33014 RVA: 0x003A2BCD File Offset: 0x003A0DCD
		// (set) Token: 0x060080F7 RID: 33015 RVA: 0x003A2BD5 File Offset: 0x003A0DD5
		public int SampleType
		{
			get
			{
				return this.m_SampleType;
			}
			set
			{
				this.m_SampleType = value;
			}
		}

		// Token: 0x170025ED RID: 9709
		// (get) Token: 0x060080F8 RID: 33016 RVA: 0x003A2BDE File Offset: 0x003A0DDE
		// (set) Token: 0x060080F9 RID: 33017 RVA: 0x003A2BE6 File Offset: 0x003A0DE6
		public double SamplePercentage
		{
			get
			{
				return this.m_SamplePercentage;
			}
			set
			{
				this.m_SamplePercentage = value;
			}
		}

		// Token: 0x170025EE RID: 9710
		// (get) Token: 0x060080FA RID: 33018 RVA: 0x003A2BEF File Offset: 0x003A0DEF
		// (set) Token: 0x060080FB RID: 33019 RVA: 0x003A2BF7 File Offset: 0x003A0DF7
		public int SharedPrincipalCount
		{
			get
			{
				return this.m_SharedPrincipalCount;
			}
			set
			{
				this.m_SharedPrincipalCount = value;
			}
		}

		// Token: 0x170025EF RID: 9711
		// (get) Token: 0x060080FC RID: 33020 RVA: 0x003A2C00 File Offset: 0x003A0E00
		// (set) Token: 0x060080FD RID: 33021 RVA: 0x003A2C08 File Offset: 0x003A0E08
		public Guid ContentDBId
		{
			get
			{
				return this.m_ContentDBId;
			}
			set
			{
				this.m_ContentDBId = value;
			}
		}

		// Token: 0x170025F0 RID: 9712
		// (get) Token: 0x060080FE RID: 33022 RVA: 0x003A2C11 File Offset: 0x003A0E11
		// (set) Token: 0x060080FF RID: 33023 RVA: 0x003A2C19 File Offset: 0x003A0E19
		public int MajorVersion
		{
			get
			{
				return this.m_MajorVersion;
			}
			set
			{
				this.m_MajorVersion = value;
			}
		}

		// Token: 0x170025F1 RID: 9713
		// (get) Token: 0x06008100 RID: 33024 RVA: 0x003A2C22 File Offset: 0x003A0E22
		// (set) Token: 0x06008101 RID: 33025 RVA: 0x003A2C2A File Offset: 0x003A0E2A
		public int MinorVersion
		{
			get
			{
				return this.m_MinorVersion;
			}
			set
			{
				this.m_MinorVersion = value;
			}
		}

		// Token: 0x06008102 RID: 33026 RVA: 0x003A2C34 File Offset: 0x003A0E34
		void ISerializableUsageEntry.GetObjectData(SPKeyValuePairSerializationInfo info)
		{
			info.AddValue("DocumentId", this.m_DocumentId);
			info.AddValue("SiteId", this.m_SiteId);
			info.AddValue("WebId", this.m_WebId);
			info.AddValue("ListId", this.m_ListId);
			info.AddValue("Type", this.m_Type);
			info.AddValue("Size", this.m_Size);
			info.AddValue("DirName", this.m_DirName);
			info.AddValue("Extension", this.m_Extension);
			info.AddValue("TimeCreated", this.m_TimeCreated);
			info.AddValue("TimeLastModified", this.m_TimeLastModified);
			info.AddValue("ScopeId", this.m_ScopeId);
			info.AddValue("IsCurrentVersion", this.m_IsCurrentVersion);
			info.AddValue("IsCheckedoutToLocal", this.m_IsCheckedoutToLocal);
			info.AddValue("SampleType", this.m_SampleType);
			info.AddValue("SamplePercentage", this.m_SamplePercentage);
			info.AddValue("SharedPrincipalCount", this.m_SharedPrincipalCount);
			info.AddValue("ContentDBId", this.m_ContentDBId);
			info.AddValue("MajorVersion", this.m_MajorVersion);
			info.AddValue("MinorVersion", this.m_MinorVersion);
		}

		// Token: 0x04004892 RID: 18578
		private Guid m_DocumentId;

		// Token: 0x04004893 RID: 18579
		private Guid m_SiteId;

		// Token: 0x04004894 RID: 18580
		private Guid m_WebId;

		// Token: 0x04004895 RID: 18581
		private Guid? m_ListId;

		// Token: 0x04004896 RID: 18582
		private byte m_Type;

		// Token: 0x04004897 RID: 18583
		private long? m_Size;

		// Token: 0x04004898 RID: 18584
		private string m_DirName;

		// Token: 0x04004899 RID: 18585
		private string m_Extension;

		// Token: 0x0400489A RID: 18586
		private DateTime m_TimeCreated;

		// Token: 0x0400489B RID: 18587
		private DateTime m_TimeLastModified;

		// Token: 0x0400489C RID: 18588
		private Guid m_ScopeId;

		// Token: 0x0400489D RID: 18589
		private bool m_IsCurrentVersion;

		// Token: 0x0400489E RID: 18590
		private int m_IsCheckedoutToLocal;

		// Token: 0x0400489F RID: 18591
		private int m_SampleType;

		// Token: 0x040048A0 RID: 18592
		private double m_SamplePercentage;

		// Token: 0x040048A1 RID: 18593
		private int m_SharedPrincipalCount;

		// Token: 0x040048A2 RID: 18594
		private Guid m_ContentDBId;

		// Token: 0x040048A3 RID: 18595
		private int m_MajorVersion;

		// Token: 0x040048A4 RID: 18596
		private int m_MinorVersion;
	}
}
