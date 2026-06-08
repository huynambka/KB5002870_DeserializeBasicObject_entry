using System;
using System.Globalization;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000C47 RID: 3143
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[Serializable]
	public sealed class SPUserProfileADImportUsageEntry : SPUsageEntry, ISerializableUsageEntry
	{
		// Token: 0x06008736 RID: 34614 RVA: 0x003C05A1 File Offset: 0x003BE7A1
		public SPUserProfileADImportUsageEntry()
		{
		}

		// Token: 0x06008737 RID: 34615 RVA: 0x003C05AC File Offset: 0x003BE7AC
		internal SPUserProfileADImportUsageEntry(SPKeyValuePairSerializationInfo info)
		{
			info.TryGetValue<DateTime>("ImportStartTime", out this.m_ImportStartTime);
			info.TryGetValue<string>("DcName", out this.m_DcName);
			info.TryGetValue<DateTime>("ImportEndTime", out this.m_ImportEndTime);
			info.TryGetValue<long>("ImportSuccessCount", out this.m_ImportSuccessCount);
			info.TryGetValue<long>("ImportFailureCount", out this.m_ImportFailureCount);
			info.TryGetValue<long>("ImportIgnoredCount", out this.m_ImportIgnoredCount);
			info.TryGetValue<long>("ImportTimeSpentInDirectory", out this.m_ImportTimeSpentInDirectory);
			info.TryGetValue<long>("ImportTimeSpentInProfile", out this.m_ImportTimeSpentInProfile);
			info.TryGetValue<long>("ImportTimeSpentInDefrag", out this.m_ImportTimeSpentInDefrag);
			info.TryGetValue<long>("ImportDefragCount", out this.m_ImportDefragCount);
			info.TryGetValue<long>("ImportMaxDefragTime", out this.m_ImportMaxDefragTime);
			info.TryGetValue<long>("RetrySuccessCount", out this.m_RetrySuccessCount);
			info.TryGetValue<long>("RetryFailureCount", out this.m_RetryFailureCount);
			info.TryGetValue<long>("RetryIgnoredCount", out this.m_RetryIgnoredCount);
			info.TryGetValue<long>("RetryTimeSpentInDirectory", out this.m_RetryTimeSpentInDirectory);
			info.TryGetValue<long>("RetryTimeSpentInProfile", out this.m_RetryTimeSpentInProfile);
			info.TryGetValue<string>("Message1", out this.m_Message1);
			info.TryGetValue<string>("Message2", out this.m_Message2);
			info.TryGetValue<string>("Message3", out this.m_Message3);
			info.TryGetValue<string>("Message4", out this.m_Message4);
			info.TryGetValue<string>("Message5", out this.m_Message5);
			info.TryGetValue<string>("Message6", out this.m_Message6);
			info.TryGetValue<string>("Message7", out this.m_Message7);
			info.TryGetValue<string>("Message8", out this.m_Message8);
			info.TryGetValue<long>("NumTenants", out this.m_NumTenants);
			info.TryGetValue<long>("NumOUs", out this.m_NumOUs);
			info.TryGetValue<long>("ExportAdds", out this.m_ExportAdds);
			info.TryGetValue<long>("ExportDeletes", out this.m_ExportDeletes);
			info.TryGetValue<long>("ExportUpdates", out this.m_ExportUpdates);
			info.TryGetValue<long>("TotalUsersInDB", out this.m_TotalUsersInDB);
			info.TryGetValue<long>("TotalGroupsInDB", out this.m_TotalGroupsInDB);
			info.TryGetValue<byte>("TerminationCode", out this.m_TerminationCode);
			info.TryGetValue<long>("TotalUsersImported", out this.m_TotalUsersImported);
			info.TryGetValue<long>("TotalGroupsImported", out this.m_TotalGroupsImported);
		}

		// Token: 0x06008738 RID: 34616 RVA: 0x003C0824 File Offset: 0x003BEA24
		public SPUserProfileADImportUsageEntry(object[] value)
			: base(value)
		{
			this.m_ImportStartTime = (DateTime)value[SPUsageEntry.CommonColumnCount];
			this.m_DcName = (string)value[SPUsageEntry.CommonColumnCount + 1];
			this.m_ImportEndTime = (DateTime)value[SPUsageEntry.CommonColumnCount + 2];
			this.m_ImportSuccessCount = (long)value[SPUsageEntry.CommonColumnCount + 3];
			this.m_ImportFailureCount = (long)value[SPUsageEntry.CommonColumnCount + 4];
			this.m_ImportIgnoredCount = (long)value[SPUsageEntry.CommonColumnCount + 5];
			this.m_ImportTimeSpentInDirectory = (long)value[SPUsageEntry.CommonColumnCount + 6];
			this.m_ImportTimeSpentInProfile = (long)value[SPUsageEntry.CommonColumnCount + 7];
			this.m_ImportTimeSpentInDefrag = (long)value[SPUsageEntry.CommonColumnCount + 8];
			this.m_ImportDefragCount = (long)value[SPUsageEntry.CommonColumnCount + 9];
			this.m_ImportMaxDefragTime = (long)value[SPUsageEntry.CommonColumnCount + 10];
			this.m_RetrySuccessCount = (long)value[SPUsageEntry.CommonColumnCount + 11];
			this.m_RetryFailureCount = (long)value[SPUsageEntry.CommonColumnCount + 12];
			this.m_RetryIgnoredCount = (long)value[SPUsageEntry.CommonColumnCount + 13];
			this.m_RetryTimeSpentInDirectory = (long)value[SPUsageEntry.CommonColumnCount + 14];
			this.m_RetryTimeSpentInProfile = (long)value[SPUsageEntry.CommonColumnCount + 15];
			this.m_Message1 = (string)value[SPUsageEntry.CommonColumnCount + 16];
			this.m_Message2 = (string)value[SPUsageEntry.CommonColumnCount + 17];
			this.m_Message3 = (string)value[SPUsageEntry.CommonColumnCount + 18];
			this.m_Message4 = (string)value[SPUsageEntry.CommonColumnCount + 19];
			this.m_Message5 = (string)value[SPUsageEntry.CommonColumnCount + 20];
			this.m_Message6 = (string)value[SPUsageEntry.CommonColumnCount + 21];
			this.m_Message7 = (string)value[SPUsageEntry.CommonColumnCount + 22];
			this.m_Message8 = (string)value[SPUsageEntry.CommonColumnCount + 23];
			this.m_NumTenants = (long)value[SPUsageEntry.CommonColumnCount + 24];
			this.m_NumOUs = (long)value[SPUsageEntry.CommonColumnCount + 25];
			this.m_ExportAdds = (long)value[SPUsageEntry.CommonColumnCount + 26];
			this.m_ExportDeletes = (long)value[SPUsageEntry.CommonColumnCount + 27];
			this.m_ExportUpdates = (long)value[SPUsageEntry.CommonColumnCount + 28];
			this.m_TotalUsersInDB = (long)value[SPUsageEntry.CommonColumnCount + 29];
			this.m_TotalGroupsInDB = (long)value[SPUsageEntry.CommonColumnCount + 30];
			this.m_TerminationCode = (byte)value[SPUsageEntry.CommonColumnCount + 31];
			this.m_TotalUsersImported = (long)value[SPUsageEntry.CommonColumnCount + 32];
			this.m_TotalGroupsImported = (long)value[SPUsageEntry.CommonColumnCount + 33];
		}

		// Token: 0x1700284E RID: 10318
		// (get) Token: 0x06008739 RID: 34617 RVA: 0x003C0AF7 File Offset: 0x003BECF7
		public override Type ParentType
		{
			get
			{
				return typeof(SPUserProfileADImportUsageDefinition);
			}
		}

		// Token: 0x1700284F RID: 10319
		// (get) Token: 0x0600873A RID: 34618 RVA: 0x003C0B03 File Offset: 0x003BED03
		// (set) Token: 0x0600873B RID: 34619 RVA: 0x003C0B0B File Offset: 0x003BED0B
		public DateTime ImportStartTime
		{
			get
			{
				return this.m_ImportStartTime;
			}
			set
			{
				this.m_ImportStartTime = value;
			}
		}

		// Token: 0x17002850 RID: 10320
		// (get) Token: 0x0600873C RID: 34620 RVA: 0x003C0B14 File Offset: 0x003BED14
		// (set) Token: 0x0600873D RID: 34621 RVA: 0x003C0B1C File Offset: 0x003BED1C
		public string DcName
		{
			get
			{
				return this.m_DcName;
			}
			set
			{
				this.m_DcName = value;
			}
		}

		// Token: 0x17002851 RID: 10321
		// (get) Token: 0x0600873E RID: 34622 RVA: 0x003C0B25 File Offset: 0x003BED25
		// (set) Token: 0x0600873F RID: 34623 RVA: 0x003C0B2D File Offset: 0x003BED2D
		public DateTime ImportEndTime
		{
			get
			{
				return this.m_ImportEndTime;
			}
			set
			{
				this.m_ImportEndTime = value;
			}
		}

		// Token: 0x17002852 RID: 10322
		// (get) Token: 0x06008740 RID: 34624 RVA: 0x003C0B36 File Offset: 0x003BED36
		// (set) Token: 0x06008741 RID: 34625 RVA: 0x003C0B3E File Offset: 0x003BED3E
		public long ImportSuccessCount
		{
			get
			{
				return this.m_ImportSuccessCount;
			}
			set
			{
				this.m_ImportSuccessCount = value;
			}
		}

		// Token: 0x17002853 RID: 10323
		// (get) Token: 0x06008742 RID: 34626 RVA: 0x003C0B47 File Offset: 0x003BED47
		// (set) Token: 0x06008743 RID: 34627 RVA: 0x003C0B4F File Offset: 0x003BED4F
		public long ImportFailureCount
		{
			get
			{
				return this.m_ImportFailureCount;
			}
			set
			{
				this.m_ImportFailureCount = value;
			}
		}

		// Token: 0x17002854 RID: 10324
		// (get) Token: 0x06008744 RID: 34628 RVA: 0x003C0B58 File Offset: 0x003BED58
		// (set) Token: 0x06008745 RID: 34629 RVA: 0x003C0B60 File Offset: 0x003BED60
		public long ImportIgnoredCount
		{
			get
			{
				return this.m_ImportIgnoredCount;
			}
			set
			{
				this.m_ImportIgnoredCount = value;
			}
		}

		// Token: 0x17002855 RID: 10325
		// (get) Token: 0x06008746 RID: 34630 RVA: 0x003C0B69 File Offset: 0x003BED69
		// (set) Token: 0x06008747 RID: 34631 RVA: 0x003C0B71 File Offset: 0x003BED71
		public long ImportTimeSpentInDirectory
		{
			get
			{
				return this.m_ImportTimeSpentInDirectory;
			}
			set
			{
				this.m_ImportTimeSpentInDirectory = value;
			}
		}

		// Token: 0x17002856 RID: 10326
		// (get) Token: 0x06008748 RID: 34632 RVA: 0x003C0B7A File Offset: 0x003BED7A
		// (set) Token: 0x06008749 RID: 34633 RVA: 0x003C0B82 File Offset: 0x003BED82
		public long ImportTimeSpentInProfile
		{
			get
			{
				return this.m_ImportTimeSpentInProfile;
			}
			set
			{
				this.m_ImportTimeSpentInProfile = value;
			}
		}

		// Token: 0x17002857 RID: 10327
		// (get) Token: 0x0600874A RID: 34634 RVA: 0x003C0B8B File Offset: 0x003BED8B
		// (set) Token: 0x0600874B RID: 34635 RVA: 0x003C0B93 File Offset: 0x003BED93
		public long ImportTimeSpentInDefrag
		{
			get
			{
				return this.m_ImportTimeSpentInDefrag;
			}
			set
			{
				this.m_ImportTimeSpentInDefrag = value;
			}
		}

		// Token: 0x17002858 RID: 10328
		// (get) Token: 0x0600874C RID: 34636 RVA: 0x003C0B9C File Offset: 0x003BED9C
		// (set) Token: 0x0600874D RID: 34637 RVA: 0x003C0BA4 File Offset: 0x003BEDA4
		public long ImportDefragCount
		{
			get
			{
				return this.m_ImportDefragCount;
			}
			set
			{
				this.m_ImportDefragCount = value;
			}
		}

		// Token: 0x17002859 RID: 10329
		// (get) Token: 0x0600874E RID: 34638 RVA: 0x003C0BAD File Offset: 0x003BEDAD
		// (set) Token: 0x0600874F RID: 34639 RVA: 0x003C0BB5 File Offset: 0x003BEDB5
		public long ImportMaxDefragTime
		{
			get
			{
				return this.m_ImportMaxDefragTime;
			}
			set
			{
				this.m_ImportMaxDefragTime = value;
			}
		}

		// Token: 0x1700285A RID: 10330
		// (get) Token: 0x06008750 RID: 34640 RVA: 0x003C0BBE File Offset: 0x003BEDBE
		// (set) Token: 0x06008751 RID: 34641 RVA: 0x003C0BC6 File Offset: 0x003BEDC6
		public long RetrySuccessCount
		{
			get
			{
				return this.m_RetrySuccessCount;
			}
			set
			{
				this.m_RetrySuccessCount = value;
			}
		}

		// Token: 0x1700285B RID: 10331
		// (get) Token: 0x06008752 RID: 34642 RVA: 0x003C0BCF File Offset: 0x003BEDCF
		// (set) Token: 0x06008753 RID: 34643 RVA: 0x003C0BD7 File Offset: 0x003BEDD7
		public long RetryFailureCount
		{
			get
			{
				return this.m_RetryFailureCount;
			}
			set
			{
				this.m_RetryFailureCount = value;
			}
		}

		// Token: 0x1700285C RID: 10332
		// (get) Token: 0x06008754 RID: 34644 RVA: 0x003C0BE0 File Offset: 0x003BEDE0
		// (set) Token: 0x06008755 RID: 34645 RVA: 0x003C0BE8 File Offset: 0x003BEDE8
		public long RetryIgnoredCount
		{
			get
			{
				return this.m_RetryIgnoredCount;
			}
			set
			{
				this.m_RetryIgnoredCount = value;
			}
		}

		// Token: 0x1700285D RID: 10333
		// (get) Token: 0x06008756 RID: 34646 RVA: 0x003C0BF1 File Offset: 0x003BEDF1
		// (set) Token: 0x06008757 RID: 34647 RVA: 0x003C0BF9 File Offset: 0x003BEDF9
		public long RetryTimeSpentInDirectory
		{
			get
			{
				return this.m_RetryTimeSpentInDirectory;
			}
			set
			{
				this.m_RetryTimeSpentInDirectory = value;
			}
		}

		// Token: 0x1700285E RID: 10334
		// (get) Token: 0x06008758 RID: 34648 RVA: 0x003C0C02 File Offset: 0x003BEE02
		// (set) Token: 0x06008759 RID: 34649 RVA: 0x003C0C0A File Offset: 0x003BEE0A
		public long RetryTimeSpentInProfile
		{
			get
			{
				return this.m_RetryTimeSpentInProfile;
			}
			set
			{
				this.m_RetryTimeSpentInProfile = value;
			}
		}

		// Token: 0x1700285F RID: 10335
		// (get) Token: 0x0600875A RID: 34650 RVA: 0x003C0C13 File Offset: 0x003BEE13
		// (set) Token: 0x0600875B RID: 34651 RVA: 0x003C0C1B File Offset: 0x003BEE1B
		public string Message1
		{
			get
			{
				return this.m_Message1;
			}
			set
			{
				this.m_Message1 = value;
			}
		}

		// Token: 0x17002860 RID: 10336
		// (get) Token: 0x0600875C RID: 34652 RVA: 0x003C0C24 File Offset: 0x003BEE24
		// (set) Token: 0x0600875D RID: 34653 RVA: 0x003C0C2C File Offset: 0x003BEE2C
		public string Message2
		{
			get
			{
				return this.m_Message2;
			}
			set
			{
				this.m_Message2 = value;
			}
		}

		// Token: 0x17002861 RID: 10337
		// (get) Token: 0x0600875E RID: 34654 RVA: 0x003C0C35 File Offset: 0x003BEE35
		// (set) Token: 0x0600875F RID: 34655 RVA: 0x003C0C3D File Offset: 0x003BEE3D
		public string Message3
		{
			get
			{
				return this.m_Message3;
			}
			set
			{
				this.m_Message3 = value;
			}
		}

		// Token: 0x17002862 RID: 10338
		// (get) Token: 0x06008760 RID: 34656 RVA: 0x003C0C46 File Offset: 0x003BEE46
		// (set) Token: 0x06008761 RID: 34657 RVA: 0x003C0C4E File Offset: 0x003BEE4E
		public string Message4
		{
			get
			{
				return this.m_Message4;
			}
			set
			{
				this.m_Message4 = value;
			}
		}

		// Token: 0x17002863 RID: 10339
		// (get) Token: 0x06008762 RID: 34658 RVA: 0x003C0C57 File Offset: 0x003BEE57
		// (set) Token: 0x06008763 RID: 34659 RVA: 0x003C0C5F File Offset: 0x003BEE5F
		public string Message5
		{
			get
			{
				return this.m_Message5;
			}
			set
			{
				this.m_Message5 = value;
			}
		}

		// Token: 0x17002864 RID: 10340
		// (get) Token: 0x06008764 RID: 34660 RVA: 0x003C0C68 File Offset: 0x003BEE68
		// (set) Token: 0x06008765 RID: 34661 RVA: 0x003C0C70 File Offset: 0x003BEE70
		public string Message6
		{
			get
			{
				return this.m_Message6;
			}
			set
			{
				this.m_Message6 = value;
			}
		}

		// Token: 0x17002865 RID: 10341
		// (get) Token: 0x06008766 RID: 34662 RVA: 0x003C0C79 File Offset: 0x003BEE79
		// (set) Token: 0x06008767 RID: 34663 RVA: 0x003C0C81 File Offset: 0x003BEE81
		public string Message7
		{
			get
			{
				return this.m_Message7;
			}
			set
			{
				this.m_Message7 = value;
			}
		}

		// Token: 0x17002866 RID: 10342
		// (get) Token: 0x06008768 RID: 34664 RVA: 0x003C0C8A File Offset: 0x003BEE8A
		// (set) Token: 0x06008769 RID: 34665 RVA: 0x003C0C92 File Offset: 0x003BEE92
		public string Message8
		{
			get
			{
				return this.m_Message8;
			}
			set
			{
				this.m_Message8 = value;
			}
		}

		// Token: 0x17002867 RID: 10343
		// (get) Token: 0x0600876A RID: 34666 RVA: 0x003C0C9B File Offset: 0x003BEE9B
		// (set) Token: 0x0600876B RID: 34667 RVA: 0x003C0CA3 File Offset: 0x003BEEA3
		public long NumTenants
		{
			get
			{
				return this.m_NumTenants;
			}
			set
			{
				this.m_NumTenants = value;
			}
		}

		// Token: 0x17002868 RID: 10344
		// (get) Token: 0x0600876C RID: 34668 RVA: 0x003C0CAC File Offset: 0x003BEEAC
		// (set) Token: 0x0600876D RID: 34669 RVA: 0x003C0CB4 File Offset: 0x003BEEB4
		public long NumOUs
		{
			get
			{
				return this.m_NumOUs;
			}
			set
			{
				this.m_NumOUs = value;
			}
		}

		// Token: 0x17002869 RID: 10345
		// (get) Token: 0x0600876E RID: 34670 RVA: 0x003C0CBD File Offset: 0x003BEEBD
		// (set) Token: 0x0600876F RID: 34671 RVA: 0x003C0CC5 File Offset: 0x003BEEC5
		public long ExportAdds
		{
			get
			{
				return this.m_ExportAdds;
			}
			set
			{
				this.m_ExportAdds = value;
			}
		}

		// Token: 0x1700286A RID: 10346
		// (get) Token: 0x06008770 RID: 34672 RVA: 0x003C0CCE File Offset: 0x003BEECE
		// (set) Token: 0x06008771 RID: 34673 RVA: 0x003C0CD6 File Offset: 0x003BEED6
		public long ExportDeletes
		{
			get
			{
				return this.m_ExportDeletes;
			}
			set
			{
				this.m_ExportDeletes = value;
			}
		}

		// Token: 0x1700286B RID: 10347
		// (get) Token: 0x06008772 RID: 34674 RVA: 0x003C0CDF File Offset: 0x003BEEDF
		// (set) Token: 0x06008773 RID: 34675 RVA: 0x003C0CE7 File Offset: 0x003BEEE7
		public long ExportUpdates
		{
			get
			{
				return this.m_ExportUpdates;
			}
			set
			{
				this.m_ExportUpdates = value;
			}
		}

		// Token: 0x1700286C RID: 10348
		// (get) Token: 0x06008774 RID: 34676 RVA: 0x003C0CF0 File Offset: 0x003BEEF0
		// (set) Token: 0x06008775 RID: 34677 RVA: 0x003C0CF8 File Offset: 0x003BEEF8
		public long TotalUsersInDB
		{
			get
			{
				return this.m_TotalUsersInDB;
			}
			set
			{
				this.m_TotalUsersInDB = value;
			}
		}

		// Token: 0x1700286D RID: 10349
		// (get) Token: 0x06008776 RID: 34678 RVA: 0x003C0D01 File Offset: 0x003BEF01
		// (set) Token: 0x06008777 RID: 34679 RVA: 0x003C0D09 File Offset: 0x003BEF09
		public long TotalGroupsInDB
		{
			get
			{
				return this.m_TotalGroupsInDB;
			}
			set
			{
				this.m_TotalGroupsInDB = value;
			}
		}

		// Token: 0x1700286E RID: 10350
		// (get) Token: 0x06008778 RID: 34680 RVA: 0x003C0D12 File Offset: 0x003BEF12
		// (set) Token: 0x06008779 RID: 34681 RVA: 0x003C0D1A File Offset: 0x003BEF1A
		public byte TerminationCode
		{
			get
			{
				return this.m_TerminationCode;
			}
			set
			{
				this.m_TerminationCode = value;
			}
		}

		// Token: 0x1700286F RID: 10351
		// (get) Token: 0x0600877A RID: 34682 RVA: 0x003C0D23 File Offset: 0x003BEF23
		// (set) Token: 0x0600877B RID: 34683 RVA: 0x003C0D2B File Offset: 0x003BEF2B
		public long TotalUsersImported
		{
			get
			{
				return this.m_TotalUsersImported;
			}
			set
			{
				this.m_TotalUsersImported = value;
			}
		}

		// Token: 0x17002870 RID: 10352
		// (get) Token: 0x0600877C RID: 34684 RVA: 0x003C0D34 File Offset: 0x003BEF34
		// (set) Token: 0x0600877D RID: 34685 RVA: 0x003C0D3C File Offset: 0x003BEF3C
		public long TotalGroupsImported
		{
			get
			{
				return this.m_TotalGroupsImported;
			}
			set
			{
				this.m_TotalGroupsImported = value;
			}
		}

		// Token: 0x0600877E RID: 34686 RVA: 0x003C0D48 File Offset: 0x003BEF48
		void ISerializableUsageEntry.GetObjectData(SPKeyValuePairSerializationInfo info)
		{
			info.AddValue("ImportStartTime", this.m_ImportStartTime);
			info.AddValue("DcName", this.m_DcName);
			info.AddValue("ImportEndTime", this.m_ImportEndTime);
			info.AddValue("ImportSuccessCount", this.m_ImportSuccessCount);
			info.AddValue("ImportFailureCount", this.m_ImportFailureCount);
			info.AddValue("ImportIgnoredCount", this.m_ImportIgnoredCount);
			info.AddValue("ImportTimeSpentInDirectory", this.m_ImportTimeSpentInDirectory);
			info.AddValue("ImportTimeSpentInProfile", this.m_ImportTimeSpentInProfile);
			info.AddValue("ImportTimeSpentInDefrag", this.m_ImportTimeSpentInDefrag);
			info.AddValue("ImportDefragCount", this.m_ImportDefragCount);
			info.AddValue("ImportMaxDefragTime", this.m_ImportMaxDefragTime);
			info.AddValue("RetrySuccessCount", this.m_RetrySuccessCount);
			info.AddValue("RetryFailureCount", this.m_RetryFailureCount);
			info.AddValue("RetryIgnoredCount", this.m_RetryIgnoredCount);
			info.AddValue("RetryTimeSpentInDirectory", this.m_RetryTimeSpentInDirectory);
			info.AddValue("RetryTimeSpentInProfile", this.m_RetryTimeSpentInProfile);
			info.AddValue("Message1", this.m_Message1);
			info.AddValue("Message2", this.m_Message2);
			info.AddValue("Message3", this.m_Message3);
			info.AddValue("Message4", this.m_Message4);
			info.AddValue("Message5", this.m_Message5);
			info.AddValue("Message6", this.m_Message6);
			info.AddValue("Message7", this.m_Message7);
			info.AddValue("Message8", this.m_Message8);
			info.AddValue("NumTenants", this.m_NumTenants);
			info.AddValue("NumOUs", this.m_NumOUs);
			info.AddValue("ExportAdds", this.m_ExportAdds);
			info.AddValue("ExportDeletes", this.m_ExportDeletes);
			info.AddValue("ExportUpdates", this.m_ExportUpdates);
			info.AddValue("TotalUsersInDB", this.m_TotalUsersInDB);
			info.AddValue("TotalGroupsInDB", this.m_TotalGroupsInDB);
			info.AddValue("TerminationCode", this.m_TerminationCode);
			info.AddValue("TotalUsersImported", this.m_TotalUsersImported);
			info.AddValue("TotalGroupsImported", this.m_TotalGroupsImported);
		}

		// Token: 0x0600877F RID: 34687 RVA: 0x003C1014 File Offset: 0x003BF214
		public string AddMessage(string format, params object[] args)
		{
			string text = string.Format(CultureInfo.InvariantCulture, format, args);
			if (string.IsNullOrEmpty(this.m_Message1))
			{
				this.m_Message1 = text;
			}
			else if (string.IsNullOrEmpty(this.m_Message2))
			{
				this.m_Message2 = text;
			}
			else if (string.IsNullOrEmpty(this.m_Message3))
			{
				this.m_Message3 = text;
			}
			else if (string.IsNullOrEmpty(this.m_Message4))
			{
				this.m_Message4 = text;
			}
			else if (string.IsNullOrEmpty(this.m_Message5))
			{
				this.m_Message5 = text;
			}
			else if (string.IsNullOrEmpty(this.m_Message6))
			{
				this.m_Message6 = text;
			}
			else if (string.IsNullOrEmpty(this.m_Message7))
			{
				this.m_Message7 = text;
			}
			else if (string.IsNullOrEmpty(this.m_Message8))
			{
				this.m_Message8 = text;
			}
			return text;
		}

		// Token: 0x04004BF2 RID: 19442
		private DateTime m_ImportStartTime;

		// Token: 0x04004BF3 RID: 19443
		private string m_DcName;

		// Token: 0x04004BF4 RID: 19444
		private DateTime m_ImportEndTime;

		// Token: 0x04004BF5 RID: 19445
		private long m_ImportSuccessCount;

		// Token: 0x04004BF6 RID: 19446
		private long m_ImportFailureCount;

		// Token: 0x04004BF7 RID: 19447
		private long m_ImportIgnoredCount;

		// Token: 0x04004BF8 RID: 19448
		private long m_ImportTimeSpentInDirectory;

		// Token: 0x04004BF9 RID: 19449
		private long m_ImportTimeSpentInProfile;

		// Token: 0x04004BFA RID: 19450
		private long m_ImportTimeSpentInDefrag;

		// Token: 0x04004BFB RID: 19451
		private long m_ImportDefragCount;

		// Token: 0x04004BFC RID: 19452
		private long m_ImportMaxDefragTime;

		// Token: 0x04004BFD RID: 19453
		private long m_RetrySuccessCount;

		// Token: 0x04004BFE RID: 19454
		private long m_RetryFailureCount;

		// Token: 0x04004BFF RID: 19455
		private long m_RetryIgnoredCount;

		// Token: 0x04004C00 RID: 19456
		private long m_RetryTimeSpentInDirectory;

		// Token: 0x04004C01 RID: 19457
		private long m_RetryTimeSpentInProfile;

		// Token: 0x04004C02 RID: 19458
		private string m_Message1;

		// Token: 0x04004C03 RID: 19459
		private string m_Message2;

		// Token: 0x04004C04 RID: 19460
		private string m_Message3;

		// Token: 0x04004C05 RID: 19461
		private string m_Message4;

		// Token: 0x04004C06 RID: 19462
		private string m_Message5;

		// Token: 0x04004C07 RID: 19463
		private string m_Message6;

		// Token: 0x04004C08 RID: 19464
		private string m_Message7;

		// Token: 0x04004C09 RID: 19465
		private string m_Message8;

		// Token: 0x04004C0A RID: 19466
		private long m_NumTenants;

		// Token: 0x04004C0B RID: 19467
		private long m_NumOUs;

		// Token: 0x04004C0C RID: 19468
		private long m_ExportAdds;

		// Token: 0x04004C0D RID: 19469
		private long m_ExportDeletes;

		// Token: 0x04004C0E RID: 19470
		private long m_ExportUpdates;

		// Token: 0x04004C0F RID: 19471
		private long m_TotalUsersInDB;

		// Token: 0x04004C10 RID: 19472
		private long m_TotalGroupsInDB;

		// Token: 0x04004C11 RID: 19473
		private byte m_TerminationCode;

		// Token: 0x04004C12 RID: 19474
		private long m_TotalUsersImported;

		// Token: 0x04004C13 RID: 19475
		private long m_TotalGroupsImported;
	}
}
