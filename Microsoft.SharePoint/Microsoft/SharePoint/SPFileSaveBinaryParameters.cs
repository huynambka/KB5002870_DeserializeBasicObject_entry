using System;
using System.Collections.Generic;
using System.IO;
using System.Security;
using System.Security.Permissions;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.CoordinatedStreamBuffer;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint
{
	// Token: 0x02001434 RID: 5172
	[SubsetCallableType]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public sealed class SPFileSaveBinaryParameters
	{
		// Token: 0x17003ED3 RID: 16083
		// (get) Token: 0x0600CF30 RID: 53040 RVA: 0x0052ACB5 File Offset: 0x00528EB5
		// (set) Token: 0x0600CF31 RID: 53041 RVA: 0x0052ACBD File Offset: 0x00528EBD
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.DebugOnly)]
		internal bool PersistBITSStreamInfo { get; set; }

		// Token: 0x17003ED4 RID: 16084
		// (get) Token: 0x0600CF32 RID: 53042 RVA: 0x0052ACC6 File Offset: 0x00528EC6
		// (set) Token: 0x0600CF33 RID: 53043 RVA: 0x0052ACCE File Offset: 0x00528ECE
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.DebugOnly)]
		internal Guid BITSSessionId { get; set; }

		// Token: 0x17003ED5 RID: 16085
		// (get) Token: 0x0600CF34 RID: 53044 RVA: 0x0052ACD7 File Offset: 0x00528ED7
		// (set) Token: 0x0600CF35 RID: 53045 RVA: 0x0052ACDF File Offset: 0x00528EDF
		internal SPVirusCheckStatus NewVirusStatus
		{
			get
			{
				return this.m_newVirusStatus;
			}
			set
			{
				this.m_newVirusStatus = value;
			}
		}

		// Token: 0x17003ED6 RID: 16086
		// (get) Token: 0x0600CF36 RID: 53046 RVA: 0x0052ACE8 File Offset: 0x00528EE8
		// (set) Token: 0x0600CF37 RID: 53047 RVA: 0x0052ACF0 File Offset: 0x00528EF0
		internal int NewVirusVendorId
		{
			get
			{
				return this.m_newVirusVendorId;
			}
			set
			{
				this.m_newVirusVendorId = value;
			}
		}

		// Token: 0x17003ED7 RID: 16087
		// (get) Token: 0x0600CF38 RID: 53048 RVA: 0x0052ACF9 File Offset: 0x00528EF9
		// (set) Token: 0x0600CF39 RID: 53049 RVA: 0x0052AD01 File Offset: 0x00528F01
		internal string NewVirusInfo
		{
			get
			{
				return this.m_newVirusInfo;
			}
			set
			{
				this.m_newVirusInfo = value;
			}
		}

		// Token: 0x17003ED8 RID: 16088
		// (get) Token: 0x0600CF3A RID: 53050 RVA: 0x0052AD0A File Offset: 0x00528F0A
		// (set) Token: 0x0600CF3B RID: 53051 RVA: 0x0052AD12 File Offset: 0x00528F12
		internal byte[] NewVirusInfoEx
		{
			get
			{
				return this.m_newVirusInfoEx;
			}
			set
			{
				this.m_newVirusInfoEx = value;
			}
		}

		// Token: 0x17003ED9 RID: 16089
		// (get) Token: 0x0600CF3C RID: 53052 RVA: 0x0052AD1B File Offset: 0x00528F1B
		// (set) Token: 0x0600CF3D RID: 53053 RVA: 0x0052AD23 File Offset: 0x00528F23
		internal long OutNextBSN
		{
			get
			{
				return this.m_nextBSN;
			}
			set
			{
				this.m_nextBSN = value;
			}
		}

		// Token: 0x17003EDA RID: 16090
		// (get) Token: 0x0600CF3E RID: 53054 RVA: 0x0052AD2C File Offset: 0x00528F2C
		// (set) Token: 0x0600CF3F RID: 53055 RVA: 0x0052AD34 File Offset: 0x00528F34
		internal bool BypassVirusScan
		{
			get
			{
				return this.m_bypassVirusScan;
			}
			set
			{
				this.m_bypassVirusScan = value;
			}
		}

		// Token: 0x17003EDB RID: 16091
		// (get) Token: 0x0600CF40 RID: 53056 RVA: 0x0052AD3D File Offset: 0x00528F3D
		// (set) Token: 0x0600CF41 RID: 53057 RVA: 0x0052AD45 File Offset: 0x00528F45
		internal bool BypassMaximumFileSizeCheck
		{
			get
			{
				return this.m_bypassMaxFileSizeCheck;
			}
			set
			{
				this.m_bypassMaxFileSizeCheck = value;
			}
		}

		// Token: 0x17003EDC RID: 16092
		// (get) Token: 0x0600CF42 RID: 53058 RVA: 0x0052AD4E File Offset: 0x00528F4E
		// (set) Token: 0x0600CF43 RID: 53059 RVA: 0x0052AD58 File Offset: 0x00528F58
		internal bool BypassSiteQuotaCheck
		{
			get
			{
				return this.m_bypassQuotaCheck;
			}
			set
			{
				SPFarm local = SPFarm.Local;
				if (local == null || !local.CurrentUserIsAdministrator())
				{
					throw new SecurityException(SPResource.GetString("AccessDenied", new object[0]));
				}
				this.m_bypassQuotaCheck = value;
			}
		}

		// Token: 0x17003EDD RID: 16093
		// (get) Token: 0x0600CF44 RID: 53060 RVA: 0x0052AD99 File Offset: 0x00528F99
		// (set) Token: 0x0600CF45 RID: 53061 RVA: 0x0052ADA1 File Offset: 0x00528FA1
		internal bool IsBackgroundSave
		{
			get
			{
				return this.m_isBackgroundSave;
			}
			set
			{
				this.m_isBackgroundSave = value;
			}
		}

		// Token: 0x17003EDE RID: 16094
		// (get) Token: 0x0600CF46 RID: 53062 RVA: 0x0052ADAA File Offset: 0x00528FAA
		// (set) Token: 0x0600CF47 RID: 53063 RVA: 0x0052ADB2 File Offset: 0x00528FB2
		public long FileSizeToSave
		{
			get
			{
				return this.m_FileSizeToSave;
			}
			set
			{
				this.m_FileSizeToSave = value;
			}
		}

		// Token: 0x17003EDF RID: 16095
		// (get) Token: 0x0600CF48 RID: 53064 RVA: 0x0052ADBB File Offset: 0x00528FBB
		// (set) Token: 0x0600CF49 RID: 53065 RVA: 0x0052ADC3 File Offset: 0x00528FC3
		internal Guid NewDocId
		{
			get
			{
				return this.m_newdocid;
			}
			set
			{
				this.m_newdocid = value;
			}
		}

		// Token: 0x17003EE0 RID: 16096
		// (get) Token: 0x0600CF4A RID: 53066 RVA: 0x0052ADCC File Offset: 0x00528FCC
		// (set) Token: 0x0600CF4B RID: 53067 RVA: 0x0052ADD4 File Offset: 0x00528FD4
		internal bool SyncUpdate
		{
			get
			{
				return this.m_syncUpdate;
			}
			set
			{
				this.m_syncUpdate = value;
			}
		}

		// Token: 0x17003EE1 RID: 16097
		// (get) Token: 0x0600CF4C RID: 53068 RVA: 0x0052ADDD File Offset: 0x00528FDD
		// (set) Token: 0x0600CF4D RID: 53069 RVA: 0x0052ADE5 File Offset: 0x00528FE5
		internal object Properties
		{
			get
			{
				return this.m_varProps;
			}
			set
			{
				this.m_varProps = value;
			}
		}

		// Token: 0x17003EE2 RID: 16098
		// (get) Token: 0x0600CF4E RID: 53070 RVA: 0x0052ADEE File Offset: 0x00528FEE
		// (set) Token: 0x0600CF4F RID: 53071 RVA: 0x0052ADF6 File Offset: 0x00528FF6
		internal DateTime TimeLastModified
		{
			get
			{
				return this.m_lastModified;
			}
			set
			{
				this.m_lastModified = value;
			}
		}

		// Token: 0x17003EE3 RID: 16099
		// (get) Token: 0x0600CF50 RID: 53072 RVA: 0x0052ADFF File Offset: 0x00528FFF
		// (set) Token: 0x0600CF51 RID: 53073 RVA: 0x0052AE07 File Offset: 0x00529007
		internal DateTime TimeCreated
		{
			get
			{
				return this.m_timeCreated;
			}
			set
			{
				this.m_timeCreated = value;
			}
		}

		// Token: 0x17003EE4 RID: 16100
		// (get) Token: 0x0600CF52 RID: 53074 RVA: 0x0052AE10 File Offset: 0x00529010
		// (set) Token: 0x0600CF53 RID: 53075 RVA: 0x0052AE18 File Offset: 0x00529018
		internal bool UseTimeCreated
		{
			get
			{
				return this.m_useTimeCreated;
			}
			set
			{
				this.m_useTimeCreated = value;
			}
		}

		// Token: 0x17003EE5 RID: 16101
		// (get) Token: 0x0600CF54 RID: 53076 RVA: 0x0052AE21 File Offset: 0x00529021
		// (set) Token: 0x0600CF55 RID: 53077 RVA: 0x0052AE29 File Offset: 0x00529029
		internal string MultiAuthEditActivityUserIds
		{
			get
			{
				return this.m_multiAuthEditActivityUserIds;
			}
			set
			{
				this.m_multiAuthEditActivityUserIds = value;
			}
		}

		// Token: 0x17003EE6 RID: 16102
		// (get) Token: 0x0600CF56 RID: 53078 RVA: 0x0052AE32 File Offset: 0x00529032
		// (set) Token: 0x0600CF57 RID: 53079 RVA: 0x0052AE3A File Offset: 0x0052903A
		internal SPUser ModifiedBy
		{
			get
			{
				return this.m_modifiedby;
			}
			set
			{
				this.m_modifiedby = value;
			}
		}

		// Token: 0x17003EE7 RID: 16103
		// (get) Token: 0x0600CF58 RID: 53080 RVA: 0x0052AE43 File Offset: 0x00529043
		// (set) Token: 0x0600CF59 RID: 53081 RVA: 0x0052AE4B File Offset: 0x0052904B
		internal bool IsMigrate
		{
			get
			{
				return this.m_isMigrate;
			}
			set
			{
				this.m_isMigrate = value;
			}
		}

		// Token: 0x17003EE8 RID: 16104
		// (get) Token: 0x0600CF5A RID: 53082 RVA: 0x0052AE54 File Offset: 0x00529054
		// (set) Token: 0x0600CF5B RID: 53083 RVA: 0x0052AE5C File Offset: 0x0052905C
		internal bool IsPublish
		{
			get
			{
				return this.m_isPublish;
			}
			set
			{
				this.m_isPublish = value;
			}
		}

		// Token: 0x17003EE9 RID: 16105
		// (get) Token: 0x0600CF5C RID: 53084 RVA: 0x0052AE65 File Offset: 0x00529065
		// (set) Token: 0x0600CF5D RID: 53085 RVA: 0x0052AE6D File Offset: 0x0052906D
		internal bool AutoCheckoutOnInvalidData
		{
			get
			{
				return this.m_autoCheckoutOnInvalidData;
			}
			set
			{
				this.m_autoCheckoutOnInvalidData = value;
			}
		}

		// Token: 0x17003EEA RID: 16106
		// (get) Token: 0x0600CF5E RID: 53086 RVA: 0x0052AE76 File Offset: 0x00529076
		// (set) Token: 0x0600CF5F RID: 53087 RVA: 0x0052AE7E File Offset: 0x0052907E
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.PerSpec)]
		internal ISPFileStreamManager FileStreamManager
		{
			get
			{
				return this.m_spfstmmgr;
			}
			set
			{
				this.m_spfstmmgr = value;
			}
		}

		// Token: 0x17003EEB RID: 16107
		// (get) Token: 0x0600CF60 RID: 53088 RVA: 0x0052AE87 File Offset: 0x00529087
		// (set) Token: 0x0600CF61 RID: 53089 RVA: 0x0052AE8F File Offset: 0x0052908F
		internal bool ValidateRequiredFields
		{
			get
			{
				return this.m_validateReqFields;
			}
			set
			{
				this.m_validateReqFields = value;
			}
		}

		// Token: 0x17003EEC RID: 16108
		// (get) Token: 0x0600CF62 RID: 53090 RVA: 0x0052AE98 File Offset: 0x00529098
		// (set) Token: 0x0600CF63 RID: 53091 RVA: 0x0052AEA0 File Offset: 0x005290A0
		internal bool OutIgnoredRequiredProperties
		{
			get
			{
				return this.m_outIgnoredRequiredProperties;
			}
			set
			{
				this.m_outIgnoredRequiredProperties = value;
			}
		}

		// Token: 0x17003EED RID: 16109
		// (get) Token: 0x0600CF64 RID: 53092 RVA: 0x0052AEA9 File Offset: 0x005290A9
		// (set) Token: 0x0600CF65 RID: 53093 RVA: 0x0052AEB1 File Offset: 0x005290B1
		internal SPFileFragmentPartition FragmentPartitionToCheck
		{
			get
			{
				return this.m_partToCheck;
			}
			set
			{
				this.m_partToCheck = value;
			}
		}

		// Token: 0x17003EEE RID: 16110
		// (get) Token: 0x0600CF66 RID: 53094 RVA: 0x0052AEBA File Offset: 0x005290BA
		// (set) Token: 0x0600CF67 RID: 53095 RVA: 0x0052AEC2 File Offset: 0x005290C2
		internal SPFileFragmentId FragmentIdToCheck
		{
			get
			{
				return this.m_fragIdToCheck;
			}
			set
			{
				this.m_fragIdToCheck = value;
			}
		}

		// Token: 0x17003EEF RID: 16111
		// (get) Token: 0x0600CF68 RID: 53096 RVA: 0x0052AECB File Offset: 0x005290CB
		// (set) Token: 0x0600CF69 RID: 53097 RVA: 0x0052AED3 File Offset: 0x005290D3
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.PerSpec)]
		public List<string> CellStoragePartitionsToDelete
		{
			get
			{
				return this.m_cellPartsToDelete;
			}
			set
			{
				this.m_cellPartsToDelete = value;
			}
		}

		// Token: 0x17003EF0 RID: 16112
		// (get) Token: 0x0600CF6A RID: 53098 RVA: 0x0052AEDC File Offset: 0x005290DC
		// (set) Token: 0x0600CF6B RID: 53099 RVA: 0x0052AEE4 File Offset: 0x005290E4
		internal SPFileFragmentPartition[] FragmentPartitionsToDelete
		{
			get
			{
				return this.m_fragpartsToDelete;
			}
			set
			{
				this.m_fragpartsToDelete = value;
			}
		}

		// Token: 0x17003EF1 RID: 16113
		// (get) Token: 0x0600CF6C RID: 53100 RVA: 0x0052AEED File Offset: 0x005290ED
		// (set) Token: 0x0600CF6D RID: 53101 RVA: 0x0052AEF5 File Offset: 0x005290F5
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.PerSpec)]
		public ISet<string> PartitionsToDelete
		{
			get
			{
				return this.m_partsToDelete;
			}
			set
			{
				this.m_partsToDelete = value;
			}
		}

		// Token: 0x17003EF2 RID: 16114
		// (get) Token: 0x0600CF6E RID: 53102 RVA: 0x0052AEFE File Offset: 0x005290FE
		// (set) Token: 0x0600CF6F RID: 53103 RVA: 0x0052AF06 File Offset: 0x00529106
		internal bool FailIfRequiredCheckout
		{
			get
			{
				return this.m_failIfRequiredCO;
			}
			set
			{
				this.m_failIfRequiredCO = value;
			}
		}

		// Token: 0x17003EF3 RID: 16115
		// (get) Token: 0x0600CF70 RID: 53104 RVA: 0x0052AF0F File Offset: 0x0052910F
		// (set) Token: 0x0600CF71 RID: 53105 RVA: 0x0052AF17 File Offset: 0x00529117
		internal SPFile.SPLockType NewLockType
		{
			get
			{
				return this.m_lockType;
			}
			set
			{
				this.m_lockType = value;
			}
		}

		// Token: 0x17003EF4 RID: 16116
		// (get) Token: 0x0600CF72 RID: 53106 RVA: 0x0052AF20 File Offset: 0x00529120
		// (set) Token: 0x0600CF73 RID: 53107 RVA: 0x0052AF28 File Offset: 0x00529128
		internal string NewLockId
		{
			get
			{
				return this.m_lockId;
			}
			set
			{
				this.m_lockId = value;
			}
		}

		// Token: 0x17003EF5 RID: 16117
		// (get) Token: 0x0600CF74 RID: 53108 RVA: 0x0052AF31 File Offset: 0x00529131
		// (set) Token: 0x0600CF75 RID: 53109 RVA: 0x0052AF39 File Offset: 0x00529139
		internal TimeSpan NewLockTimeout
		{
			get
			{
				return this.m_lockTimeout;
			}
			set
			{
				this.m_lockTimeout = value;
			}
		}

		// Token: 0x17003EF6 RID: 16118
		// (get) Token: 0x0600CF76 RID: 53110 RVA: 0x0052AF42 File Offset: 0x00529142
		// (set) Token: 0x0600CF77 RID: 53111 RVA: 0x0052AF4A File Offset: 0x0052914A
		internal bool RefreshLock
		{
			get
			{
				return this.m_refreshLock;
			}
			set
			{
				this.m_refreshLock = value;
			}
		}

		// Token: 0x17003EF7 RID: 16119
		// (get) Token: 0x0600CF78 RID: 53112 RVA: 0x0052AF53 File Offset: 0x00529153
		// (set) Token: 0x0600CF79 RID: 53113 RVA: 0x0052AF5B File Offset: 0x0052915B
		public string LockIdMatch
		{
			get
			{
				return this.m_strLockIdMatch;
			}
			set
			{
				this.m_strLockIdMatch = value;
			}
		}

		// Token: 0x17003EF8 RID: 16120
		// (get) Token: 0x0600CF7A RID: 53114 RVA: 0x0052AF64 File Offset: 0x00529164
		// (set) Token: 0x0600CF7B RID: 53115 RVA: 0x0052AF6C File Offset: 0x0052916C
		public string CheckInComment
		{
			get
			{
				return this.m_strCheckInComment;
			}
			set
			{
				this.m_strCheckInComment = value;
			}
		}

		// Token: 0x17003EF9 RID: 16121
		// (get) Token: 0x0600CF7C RID: 53116 RVA: 0x0052AF75 File Offset: 0x00529175
		// (set) Token: 0x0600CF7D RID: 53117 RVA: 0x0052AF7D File Offset: 0x0052917D
		public bool CheckRequiredFields
		{
			get
			{
				return this.m_bCheckRequiredFields;
			}
			set
			{
				this.m_bCheckRequiredFields = value;
			}
		}

		// Token: 0x17003EFA RID: 16122
		// (get) Token: 0x0600CF7E RID: 53118 RVA: 0x0052AF86 File Offset: 0x00529186
		// (set) Token: 0x0600CF7F RID: 53119 RVA: 0x0052AF8E File Offset: 0x0052918E
		public bool CreateVersion
		{
			get
			{
				return this.m_bCreateVersion;
			}
			set
			{
				this.m_bCreateVersion = value;
			}
		}

		// Token: 0x17003EFB RID: 16123
		// (get) Token: 0x0600CF80 RID: 53120 RVA: 0x0052AF97 File Offset: 0x00529197
		// (set) Token: 0x0600CF81 RID: 53121 RVA: 0x0052AF9F File Offset: 0x0052919F
		public string ETagMatch
		{
			get
			{
				return this.m_strEtagMatch;
			}
			set
			{
				this.m_strEtagMatch = value;
			}
		}

		// Token: 0x17003EFC RID: 16124
		// (get) Token: 0x0600CF82 RID: 53122 RVA: 0x0052AFA8 File Offset: 0x005291A8
		// (set) Token: 0x0600CF83 RID: 53123 RVA: 0x0052AFB0 File Offset: 0x005291B0
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.MarshalByRefObject)]
		public Stream FileFormatMetaInfo
		{
			get
			{
				return this.m_strmFileFormatMetaInfo;
			}
			set
			{
				this.m_strmFileFormatMetaInfo = value;
			}
		}

		// Token: 0x17003EFD RID: 16125
		// (get) Token: 0x0600CF84 RID: 53124 RVA: 0x0052AFB9 File Offset: 0x005291B9
		// (set) Token: 0x0600CF85 RID: 53125 RVA: 0x0052AFC1 File Offset: 0x005291C1
		public bool ThrowOnVirusFound
		{
			get
			{
				return this.m_bThrowOnVirusFound;
			}
			set
			{
				this.m_bThrowOnVirusFound = value;
			}
		}

		// Token: 0x17003EFE RID: 16126
		// (get) Token: 0x0600CF86 RID: 53126 RVA: 0x0052AFCA File Offset: 0x005291CA
		// (set) Token: 0x0600CF87 RID: 53127 RVA: 0x0052AFD2 File Offset: 0x005291D2
		public string OutETagNew
		{
			get
			{
				return this.m_strETagNew;
			}
			internal set
			{
				this.m_strETagNew = value;
			}
		}

		// Token: 0x17003EFF RID: 16127
		// (get) Token: 0x0600CF88 RID: 53128 RVA: 0x0052AFDB File Offset: 0x005291DB
		// (set) Token: 0x0600CF89 RID: 53129 RVA: 0x0052AFE3 File Offset: 0x005291E3
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.DebugOnly)]
		internal SPFileBITSStreamInfo OutBITSStreamInfo { get; set; }

		// Token: 0x17003F00 RID: 16128
		// (get) Token: 0x0600CF8A RID: 53130 RVA: 0x0052AFEC File Offset: 0x005291EC
		// (set) Token: 0x0600CF8B RID: 53131 RVA: 0x0052AFF4 File Offset: 0x005291F4
		public SPVirusCheckStatus OutVirusCheckStatus
		{
			get
			{
				return this.m_vcs;
			}
			internal set
			{
				this.m_vcs = value;
			}
		}

		// Token: 0x17003F01 RID: 16129
		// (get) Token: 0x0600CF8C RID: 53132 RVA: 0x0052AFFD File Offset: 0x005291FD
		// (set) Token: 0x0600CF8D RID: 53133 RVA: 0x0052B005 File Offset: 0x00529205
		public string OutVirusCheckMessage
		{
			get
			{
				return this.m_strVirusCheckMessage;
			}
			internal set
			{
				this.m_strVirusCheckMessage = value;
			}
		}

		// Token: 0x17003F02 RID: 16130
		// (get) Token: 0x0600CF8E RID: 53134 RVA: 0x0052B00E File Offset: 0x0052920E
		// (set) Token: 0x0600CF8F RID: 53135 RVA: 0x0052B016 File Offset: 0x00529216
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.PerSpec)]
		public bool RequireWebFilePermissions
		{
			get
			{
				return this.m_requireWebFilePermissions;
			}
			set
			{
				this.m_requireWebFilePermissions = value;
			}
		}

		// Token: 0x17003F03 RID: 16131
		// (get) Token: 0x0600CF90 RID: 53136 RVA: 0x0052B01F File Offset: 0x0052921F
		// (set) Token: 0x0600CF91 RID: 53137 RVA: 0x0052B027 File Offset: 0x00529227
		internal bool UseTimeLastModified
		{
			get
			{
				return this.m_useTimeLastModified;
			}
			set
			{
				this.m_useTimeLastModified = value;
			}
		}

		// Token: 0x17003F04 RID: 16132
		// (get) Token: 0x0600CF92 RID: 53138 RVA: 0x0052B030 File Offset: 0x00529230
		// (set) Token: 0x0600CF93 RID: 53139 RVA: 0x0052B038 File Offset: 0x00529238
		internal Guid OriginatorId { get; set; }

		// Token: 0x17003F05 RID: 16133
		// (get) Token: 0x0600CF94 RID: 53140 RVA: 0x0052B041 File Offset: 0x00529241
		// (set) Token: 0x0600CF95 RID: 53141 RVA: 0x0052B049 File Offset: 0x00529249
		internal string OneNoteClientFileId
		{
			get
			{
				return this.m_onenoteClientFileId;
			}
			set
			{
				this.m_onenoteClientFileId = value;
			}
		}

		// Token: 0x0400849C RID: 33948
		private string m_strLockIdMatch;

		// Token: 0x0400849D RID: 33949
		private string m_strCheckInComment = string.Empty;

		// Token: 0x0400849E RID: 33950
		private bool m_bCheckRequiredFields = true;

		// Token: 0x0400849F RID: 33951
		private bool m_bCreateVersion;

		// Token: 0x040084A0 RID: 33952
		private string m_strEtagMatch;

		// Token: 0x040084A1 RID: 33953
		private Stream m_strmFileFormatMetaInfo;

		// Token: 0x040084A2 RID: 33954
		private string m_strETagNew;

		// Token: 0x040084A3 RID: 33955
		private bool m_bThrowOnVirusFound = true;

		// Token: 0x040084A4 RID: 33956
		private SPVirusCheckStatus m_vcs;

		// Token: 0x040084A5 RID: 33957
		private string m_strVirusCheckMessage;

		// Token: 0x040084A6 RID: 33958
		private TimeSpan m_lockTimeout = TimeSpan.Zero;

		// Token: 0x040084A7 RID: 33959
		private string m_lockId;

		// Token: 0x040084A8 RID: 33960
		private SPFile.SPLockType m_lockType = SPFile.SPLockType.None;

		// Token: 0x040084A9 RID: 33961
		private SPFileFragmentPartition m_partToCheck;

		// Token: 0x040084AA RID: 33962
		private SPFileFragmentId m_fragIdToCheck;

		// Token: 0x040084AB RID: 33963
		private SPFileFragmentPartition[] m_fragpartsToDelete;

		// Token: 0x040084AC RID: 33964
		private ISet<string> m_partsToDelete;

		// Token: 0x040084AD RID: 33965
		private bool m_refreshLock;

		// Token: 0x040084AE RID: 33966
		private bool m_requireWebFilePermissions = true;

		// Token: 0x040084AF RID: 33967
		private List<string> m_cellPartsToDelete;

		// Token: 0x040084B0 RID: 33968
		private bool m_failIfRequiredCO;

		// Token: 0x040084B1 RID: 33969
		private bool m_outIgnoredRequiredProperties;

		// Token: 0x040084B2 RID: 33970
		private bool m_validateReqFields;

		// Token: 0x040084B3 RID: 33971
		private ISPFileStreamManager m_spfstmmgr;

		// Token: 0x040084B4 RID: 33972
		private bool m_autoCheckoutOnInvalidData = true;

		// Token: 0x040084B5 RID: 33973
		private bool m_isMigrate;

		// Token: 0x040084B6 RID: 33974
		private bool m_isPublish;

		// Token: 0x040084B7 RID: 33975
		private SPUser m_modifiedby;

		// Token: 0x040084B8 RID: 33976
		private DateTime m_lastModified = DateTime.MinValue;

		// Token: 0x040084B9 RID: 33977
		private object m_varProps;

		// Token: 0x040084BA RID: 33978
		private bool m_syncUpdate;

		// Token: 0x040084BB RID: 33979
		private Guid m_newdocid = Guid.Empty;

		// Token: 0x040084BC RID: 33980
		private long m_FileSizeToSave = -1L;

		// Token: 0x040084BD RID: 33981
		private bool m_isBackgroundSave;

		// Token: 0x040084BE RID: 33982
		private bool m_bypassMaxFileSizeCheck;

		// Token: 0x040084BF RID: 33983
		private bool m_bypassVirusScan;

		// Token: 0x040084C0 RID: 33984
		private bool m_bypassQuotaCheck;

		// Token: 0x040084C1 RID: 33985
		private long m_nextBSN;

		// Token: 0x040084C2 RID: 33986
		private SPVirusCheckStatus m_newVirusStatus;

		// Token: 0x040084C3 RID: 33987
		private int m_newVirusVendorId;

		// Token: 0x040084C4 RID: 33988
		private string m_newVirusInfo;

		// Token: 0x040084C5 RID: 33989
		private byte[] m_newVirusInfoEx;

		// Token: 0x040084C6 RID: 33990
		private bool m_useTimeLastModified;

		// Token: 0x040084C7 RID: 33991
		private DateTime m_timeCreated = DateTime.MinValue;

		// Token: 0x040084C8 RID: 33992
		private bool m_useTimeCreated;

		// Token: 0x040084C9 RID: 33993
		private string m_multiAuthEditActivityUserIds;

		// Token: 0x040084CA RID: 33994
		private string m_onenoteClientFileId;
	}
}
