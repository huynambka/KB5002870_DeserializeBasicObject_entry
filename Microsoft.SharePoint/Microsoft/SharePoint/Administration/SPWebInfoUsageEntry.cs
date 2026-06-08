using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000BC8 RID: 3016
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[Serializable]
	public sealed class SPWebInfoUsageEntry : SPUsageEntry, ISerializableUsageEntry
	{
		// Token: 0x06007FF1 RID: 32753 RVA: 0x003A051B File Offset: 0x0039E71B
		internal SPWebInfoUsageEntry()
		{
		}

		// Token: 0x06007FF2 RID: 32754 RVA: 0x003A0524 File Offset: 0x0039E724
		internal SPWebInfoUsageEntry(SPKeyValuePairSerializationInfo info)
			: base(info)
		{
			info.TryGetValue<Guid?>("WebId", out this.m_WebId);
			info.TryGetValue<Guid?>("ContentDBId", out this.m_ContentDBId);
			info.TryGetValue<Guid?>("SiteId", out this.m_SiteId);
			info.TryGetValue<Guid?>("ParentWebId", out this.m_ParentWebId);
			info.TryGetValue<DateTime>("TimeCreated", out this.m_TimeCreated);
			info.TryGetValue<DateTime?>("DayLastAccessed", out this.m_DayLastAccessed);
			info.TryGetValue<int>("WebTemplate", out this.m_WebTemplate);
			info.TryGetValue<string>("MasterUrl", out this.m_MasterUrl);
			info.TryGetValue<string>("CustomMasterUrl", out this.m_CustomMasterUrl);
			info.TryGetValue<uint>("Language", out this.m_Language);
			info.TryGetValue<bool>("AllowMUI", out this.m_AllowMUI);
			info.TryGetValue<string>("AlternateMUICultures", out this.m_AlternateMUICultures);
			info.TryGetValue<bool>("OverwriteMUICultures", out this.m_OverwriteMUICultures);
			info.TryGetValue<string>("ThemeDefinition", out this.m_ThemeDefinition);
			info.TryGetValue<string>("AlternateCSSUrl", out this.m_AlternateCssUrl);
			info.TryGetValue<string>("CustomizedCss", out this.m_CustomizedCss);
			info.TryGetValue<string>("CustomJSUrl", out this.m_CustomJavaScriptFileUrl);
			info.TryGetValue<string>("AlternateHeaderURL", out this.m_AlternateHeaderUrl);
			info.TryGetValue<string>("SiteLogoURL", out this.m_SiteLogoUrl);
		}

		// Token: 0x06007FF3 RID: 32755 RVA: 0x003A0690 File Offset: 0x0039E890
		public SPWebInfoUsageEntry(object[] value)
			: base(value)
		{
			this.m_WebId = (Guid?)value[SPUsageEntry.CommonColumnCount];
			this.m_ContentDBId = (Guid?)value[SPUsageEntry.CommonColumnCount + 1];
			this.m_SiteId = (Guid?)value[SPUsageEntry.CommonColumnCount + 2];
			this.m_ParentWebId = (Guid?)value[SPUsageEntry.CommonColumnCount + 3];
			this.m_TimeCreated = (DateTime)value[SPUsageEntry.CommonColumnCount + 4];
			this.m_DayLastAccessed = (DateTime?)value[SPUsageEntry.CommonColumnCount + 5];
			this.m_WebTemplate = (int)value[SPUsageEntry.CommonColumnCount + 6];
			this.m_MasterUrl = (string)value[SPUsageEntry.CommonColumnCount + 7];
			this.m_CustomMasterUrl = (string)value[SPUsageEntry.CommonColumnCount + 8];
			this.m_Language = (uint)value[SPUsageEntry.CommonColumnCount + 9];
			this.m_AllowMUI = (bool)value[SPUsageEntry.CommonColumnCount + 10];
			this.m_AlternateMUICultures = (string)value[SPUsageEntry.CommonColumnCount + 11];
			this.m_OverwriteMUICultures = (bool)value[SPUsageEntry.CommonColumnCount + 12];
			this.m_ThemeDefinition = (string)value[SPUsageEntry.CommonColumnCount + 13];
			this.m_AlternateCssUrl = (string)value[SPUsageEntry.CommonColumnCount + 14];
			this.m_CustomizedCss = (string)value[SPUsageEntry.CommonColumnCount + 15];
			this.m_CustomJavaScriptFileUrl = (string)value[SPUsageEntry.CommonColumnCount + 16];
			this.m_AlternateHeaderUrl = (string)value[SPUsageEntry.CommonColumnCount + 17];
			this.m_SiteLogoUrl = (string)value[SPUsageEntry.CommonColumnCount + 18];
		}

		// Token: 0x1700256D RID: 9581
		// (get) Token: 0x06007FF4 RID: 32756 RVA: 0x003A0828 File Offset: 0x0039EA28
		public override Type ParentType
		{
			get
			{
				return typeof(SPWebInfoUsageDefinition);
			}
		}

		// Token: 0x1700256E RID: 9582
		// (get) Token: 0x06007FF5 RID: 32757 RVA: 0x003A0834 File Offset: 0x0039EA34
		// (set) Token: 0x06007FF6 RID: 32758 RVA: 0x003A083C File Offset: 0x0039EA3C
		public Guid? WebId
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

		// Token: 0x1700256F RID: 9583
		// (get) Token: 0x06007FF7 RID: 32759 RVA: 0x003A0845 File Offset: 0x0039EA45
		// (set) Token: 0x06007FF8 RID: 32760 RVA: 0x003A084D File Offset: 0x0039EA4D
		public Guid? ContentDBId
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

		// Token: 0x17002570 RID: 9584
		// (get) Token: 0x06007FF9 RID: 32761 RVA: 0x003A0856 File Offset: 0x0039EA56
		// (set) Token: 0x06007FFA RID: 32762 RVA: 0x003A085E File Offset: 0x0039EA5E
		public Guid? SiteId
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

		// Token: 0x17002571 RID: 9585
		// (get) Token: 0x06007FFB RID: 32763 RVA: 0x003A0867 File Offset: 0x0039EA67
		// (set) Token: 0x06007FFC RID: 32764 RVA: 0x003A086F File Offset: 0x0039EA6F
		public uint Language
		{
			get
			{
				return this.m_Language;
			}
			set
			{
				this.m_Language = value;
			}
		}

		// Token: 0x17002572 RID: 9586
		// (get) Token: 0x06007FFD RID: 32765 RVA: 0x003A0878 File Offset: 0x0039EA78
		// (set) Token: 0x06007FFE RID: 32766 RVA: 0x003A0880 File Offset: 0x0039EA80
		public Guid? ParentWebId
		{
			get
			{
				return this.m_ParentWebId;
			}
			set
			{
				this.m_ParentWebId = value;
			}
		}

		// Token: 0x17002573 RID: 9587
		// (get) Token: 0x06007FFF RID: 32767 RVA: 0x003A0889 File Offset: 0x0039EA89
		// (set) Token: 0x06008000 RID: 32768 RVA: 0x003A0891 File Offset: 0x0039EA91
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

		// Token: 0x17002574 RID: 9588
		// (get) Token: 0x06008001 RID: 32769 RVA: 0x003A089A File Offset: 0x0039EA9A
		// (set) Token: 0x06008002 RID: 32770 RVA: 0x003A08A2 File Offset: 0x0039EAA2
		public DateTime? DayLastAccessed
		{
			get
			{
				return this.m_DayLastAccessed;
			}
			set
			{
				this.m_DayLastAccessed = value;
			}
		}

		// Token: 0x17002575 RID: 9589
		// (get) Token: 0x06008003 RID: 32771 RVA: 0x003A08AB File Offset: 0x0039EAAB
		// (set) Token: 0x06008004 RID: 32772 RVA: 0x003A08B3 File Offset: 0x0039EAB3
		public int WebTemplate
		{
			get
			{
				return this.m_WebTemplate;
			}
			set
			{
				this.m_WebTemplate = value;
			}
		}

		// Token: 0x17002576 RID: 9590
		// (get) Token: 0x06008005 RID: 32773 RVA: 0x003A08BC File Offset: 0x0039EABC
		// (set) Token: 0x06008006 RID: 32774 RVA: 0x003A08C4 File Offset: 0x0039EAC4
		public string MasterUrl
		{
			get
			{
				return this.m_MasterUrl;
			}
			set
			{
				this.m_MasterUrl = value;
			}
		}

		// Token: 0x17002577 RID: 9591
		// (get) Token: 0x06008007 RID: 32775 RVA: 0x003A08CD File Offset: 0x0039EACD
		// (set) Token: 0x06008008 RID: 32776 RVA: 0x003A08D5 File Offset: 0x0039EAD5
		public string CustomMasterUrl
		{
			get
			{
				return this.m_CustomMasterUrl;
			}
			set
			{
				this.m_CustomMasterUrl = value;
			}
		}

		// Token: 0x17002578 RID: 9592
		// (get) Token: 0x06008009 RID: 32777 RVA: 0x003A08DE File Offset: 0x0039EADE
		// (set) Token: 0x0600800A RID: 32778 RVA: 0x003A08E6 File Offset: 0x0039EAE6
		public bool AllowMUI
		{
			get
			{
				return this.m_AllowMUI;
			}
			set
			{
				this.m_AllowMUI = value;
			}
		}

		// Token: 0x17002579 RID: 9593
		// (get) Token: 0x0600800B RID: 32779 RVA: 0x003A08EF File Offset: 0x0039EAEF
		// (set) Token: 0x0600800C RID: 32780 RVA: 0x003A08F7 File Offset: 0x0039EAF7
		public string AlternateMUICultures
		{
			get
			{
				return this.m_AlternateMUICultures;
			}
			set
			{
				this.m_AlternateMUICultures = value;
			}
		}

		// Token: 0x1700257A RID: 9594
		// (get) Token: 0x0600800D RID: 32781 RVA: 0x003A0900 File Offset: 0x0039EB00
		// (set) Token: 0x0600800E RID: 32782 RVA: 0x003A0908 File Offset: 0x0039EB08
		public bool OverwriteMUICultures
		{
			get
			{
				return this.m_OverwriteMUICultures;
			}
			set
			{
				this.m_OverwriteMUICultures = value;
			}
		}

		// Token: 0x1700257B RID: 9595
		// (get) Token: 0x0600800F RID: 32783 RVA: 0x003A0911 File Offset: 0x0039EB11
		// (set) Token: 0x06008010 RID: 32784 RVA: 0x003A0919 File Offset: 0x0039EB19
		public string ThemeDefinition
		{
			get
			{
				return this.m_ThemeDefinition;
			}
			set
			{
				this.m_ThemeDefinition = value;
			}
		}

		// Token: 0x1700257C RID: 9596
		// (get) Token: 0x06008011 RID: 32785 RVA: 0x003A0922 File Offset: 0x0039EB22
		// (set) Token: 0x06008012 RID: 32786 RVA: 0x003A092A File Offset: 0x0039EB2A
		public string AlternateCssUrl
		{
			get
			{
				return this.m_AlternateCssUrl;
			}
			set
			{
				this.m_AlternateCssUrl = value;
			}
		}

		// Token: 0x1700257D RID: 9597
		// (get) Token: 0x06008013 RID: 32787 RVA: 0x003A0933 File Offset: 0x0039EB33
		// (set) Token: 0x06008014 RID: 32788 RVA: 0x003A093B File Offset: 0x0039EB3B
		public string CustomizedCss
		{
			get
			{
				return this.m_CustomizedCss;
			}
			set
			{
				this.m_CustomizedCss = value;
			}
		}

		// Token: 0x1700257E RID: 9598
		// (get) Token: 0x06008015 RID: 32789 RVA: 0x003A0944 File Offset: 0x0039EB44
		// (set) Token: 0x06008016 RID: 32790 RVA: 0x003A094C File Offset: 0x0039EB4C
		public string CustomJavaScriptFileUrl
		{
			get
			{
				return this.m_CustomJavaScriptFileUrl;
			}
			set
			{
				this.m_CustomJavaScriptFileUrl = value;
			}
		}

		// Token: 0x1700257F RID: 9599
		// (get) Token: 0x06008017 RID: 32791 RVA: 0x003A0955 File Offset: 0x0039EB55
		// (set) Token: 0x06008018 RID: 32792 RVA: 0x003A095D File Offset: 0x0039EB5D
		public string AlternateHeaderUrl
		{
			get
			{
				return this.m_AlternateHeaderUrl;
			}
			set
			{
				this.m_AlternateHeaderUrl = value;
			}
		}

		// Token: 0x17002580 RID: 9600
		// (get) Token: 0x06008019 RID: 32793 RVA: 0x003A0966 File Offset: 0x0039EB66
		// (set) Token: 0x0600801A RID: 32794 RVA: 0x003A096E File Offset: 0x0039EB6E
		public string SiteLogoUrl
		{
			get
			{
				return this.m_SiteLogoUrl;
			}
			set
			{
				this.m_SiteLogoUrl = value;
			}
		}

		// Token: 0x0600801B RID: 32795 RVA: 0x003A0978 File Offset: 0x0039EB78
		void ISerializableUsageEntry.GetObjectData(SPKeyValuePairSerializationInfo info)
		{
			info.AddValue("WebId", this.m_WebId);
			info.AddValue("ContentDBId", this.m_ContentDBId);
			info.AddValue("SiteId", this.m_SiteId);
			info.AddValue("ParentWebId", this.m_ParentWebId);
			info.AddValue("TimeCreated", this.m_TimeCreated);
			info.AddValue("DayLastAccessed", this.m_DayLastAccessed);
			info.AddValue("WebTemplate", this.m_WebTemplate);
			info.AddValue("MasterUrl", this.m_MasterUrl);
			info.AddValue("CustomMasterUrl", this.m_CustomMasterUrl);
			info.AddValue("Language", this.m_Language);
			info.AddValue("AllowMUI", this.m_AllowMUI);
			info.AddValue("AlternateMUICultures", this.m_AlternateMUICultures);
			info.AddValue("OverwriteMUICultures", this.m_OverwriteMUICultures);
			info.AddValue("ThemeDefinition", this.m_ThemeDefinition);
			info.AddValue("AlternateCssUrl", this.m_AlternateCssUrl);
			info.AddValue("CustomizedCss", this.m_CustomizedCss);
			info.AddValue("CustomJavaScriptFileUrl", this.m_CustomJavaScriptFileUrl);
			info.AddValue("AlternateHeaderUrl", this.m_AlternateHeaderUrl);
			info.AddValue("SiteLogoUrl", this.m_SiteLogoUrl);
		}

		// Token: 0x0400483A RID: 18490
		private Guid? m_WebId;

		// Token: 0x0400483B RID: 18491
		private Guid? m_ContentDBId;

		// Token: 0x0400483C RID: 18492
		private Guid? m_SiteId;

		// Token: 0x0400483D RID: 18493
		private Guid? m_ParentWebId;

		// Token: 0x0400483E RID: 18494
		private DateTime m_TimeCreated;

		// Token: 0x0400483F RID: 18495
		private DateTime? m_DayLastAccessed;

		// Token: 0x04004840 RID: 18496
		private int m_WebTemplate;

		// Token: 0x04004841 RID: 18497
		private string m_MasterUrl;

		// Token: 0x04004842 RID: 18498
		private string m_CustomMasterUrl;

		// Token: 0x04004843 RID: 18499
		private uint m_Language;

		// Token: 0x04004844 RID: 18500
		private bool m_AllowMUI;

		// Token: 0x04004845 RID: 18501
		private string m_AlternateMUICultures;

		// Token: 0x04004846 RID: 18502
		private bool m_OverwriteMUICultures;

		// Token: 0x04004847 RID: 18503
		private string m_ThemeDefinition;

		// Token: 0x04004848 RID: 18504
		private string m_AlternateCssUrl;

		// Token: 0x04004849 RID: 18505
		private string m_CustomizedCss;

		// Token: 0x0400484A RID: 18506
		private string m_CustomJavaScriptFileUrl;

		// Token: 0x0400484B RID: 18507
		private string m_AlternateHeaderUrl;

		// Token: 0x0400484C RID: 18508
		private string m_SiteLogoUrl;
	}
}
