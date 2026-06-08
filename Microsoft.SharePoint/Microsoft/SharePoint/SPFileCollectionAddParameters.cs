using System;
using System.Collections;
using System.IO;
using System.Security.Permissions;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint
{
	// Token: 0x0200147A RID: 5242
	[SubsetCallableType]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public sealed class SPFileCollectionAddParameters
	{
		// Token: 0x170040A1 RID: 16545
		// (get) Token: 0x0600D3D3 RID: 54227 RVA: 0x00541A83 File Offset: 0x0053FC83
		// (set) Token: 0x0600D3D4 RID: 54228 RVA: 0x00541A8B File Offset: 0x0053FC8B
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

		// Token: 0x170040A2 RID: 16546
		// (get) Token: 0x0600D3D5 RID: 54229 RVA: 0x00541A94 File Offset: 0x0053FC94
		// (set) Token: 0x0600D3D6 RID: 54230 RVA: 0x00541A9C File Offset: 0x0053FC9C
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.PerSpec)]
		internal SPFileStreamManager FileStreamManager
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

		// Token: 0x170040A3 RID: 16547
		// (get) Token: 0x0600D3D7 RID: 54231 RVA: 0x00541AA5 File Offset: 0x0053FCA5
		// (set) Token: 0x0600D3D8 RID: 54232 RVA: 0x00541AAD File Offset: 0x0053FCAD
		public Hashtable Properties
		{
			get
			{
				return this.m_htProps;
			}
			set
			{
				this.m_htProps = value;
				this.DemoteProperties = true;
			}
		}

		// Token: 0x170040A4 RID: 16548
		// (get) Token: 0x0600D3D9 RID: 54233 RVA: 0x00541ABD File Offset: 0x0053FCBD
		// (set) Token: 0x0600D3DA RID: 54234 RVA: 0x00541AC5 File Offset: 0x0053FCC5
		internal bool DemoteProperties { get; private set; }

		// Token: 0x170040A5 RID: 16549
		// (get) Token: 0x0600D3DB RID: 54235 RVA: 0x00541ACE File Offset: 0x0053FCCE
		// (set) Token: 0x0600D3DC RID: 54236 RVA: 0x00541AF6 File Offset: 0x0053FCF6
		internal object PropertiesArray
		{
			get
			{
				if (this.m_htProps != null)
				{
					this.m_props = null;
					SPUtility.UpdateArrayFromHashtable(ref this.m_props, this.m_htProps);
				}
				return this.m_props;
			}
			set
			{
				if (this.DemoteProperties)
				{
					throw new InvalidOperationException("Cannot set both Properties and PropertiesArray");
				}
				this.m_props = value;
			}
		}

		// Token: 0x170040A6 RID: 16550
		// (get) Token: 0x0600D3DD RID: 54237 RVA: 0x00541B12 File Offset: 0x0053FD12
		// (set) Token: 0x0600D3DE RID: 54238 RVA: 0x00541B1A File Offset: 0x0053FD1A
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

		// Token: 0x170040A7 RID: 16551
		// (get) Token: 0x0600D3DF RID: 54239 RVA: 0x00541B23 File Offset: 0x0053FD23
		// (set) Token: 0x0600D3E0 RID: 54240 RVA: 0x00541B2B File Offset: 0x0053FD2B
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

		// Token: 0x170040A8 RID: 16552
		// (get) Token: 0x0600D3E1 RID: 54241 RVA: 0x00541B34 File Offset: 0x0053FD34
		// (set) Token: 0x0600D3E2 RID: 54242 RVA: 0x00541B3C File Offset: 0x0053FD3C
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

		// Token: 0x170040A9 RID: 16553
		// (get) Token: 0x0600D3E3 RID: 54243 RVA: 0x00541B45 File Offset: 0x0053FD45
		// (set) Token: 0x0600D3E4 RID: 54244 RVA: 0x00541B4D File Offset: 0x0053FD4D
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

		// Token: 0x170040AA RID: 16554
		// (get) Token: 0x0600D3E5 RID: 54245 RVA: 0x00541B56 File Offset: 0x0053FD56
		// (set) Token: 0x0600D3E6 RID: 54246 RVA: 0x00541B5E File Offset: 0x0053FD5E
		internal SPFile.SPLockType LockType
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

		// Token: 0x170040AB RID: 16555
		// (get) Token: 0x0600D3E7 RID: 54247 RVA: 0x00541B67 File Offset: 0x0053FD67
		// (set) Token: 0x0600D3E8 RID: 54248 RVA: 0x00541B6F File Offset: 0x0053FD6F
		internal string LockId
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

		// Token: 0x170040AC RID: 16556
		// (get) Token: 0x0600D3E9 RID: 54249 RVA: 0x00541B78 File Offset: 0x0053FD78
		// (set) Token: 0x0600D3EA RID: 54250 RVA: 0x00541B80 File Offset: 0x0053FD80
		internal TimeSpan LockTimeout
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

		// Token: 0x170040AD RID: 16557
		// (get) Token: 0x0600D3EB RID: 54251 RVA: 0x00541B89 File Offset: 0x0053FD89
		// (set) Token: 0x0600D3EC RID: 54252 RVA: 0x00541B91 File Offset: 0x0053FD91
		internal bool CreateParentFolder
		{
			get
			{
				return this.m_fCreateParentFolder;
			}
			set
			{
				this.m_fCreateParentFolder = value;
			}
		}

		// Token: 0x170040AE RID: 16558
		// (get) Token: 0x0600D3ED RID: 54253 RVA: 0x00541B9A File Offset: 0x0053FD9A
		// (set) Token: 0x0600D3EE RID: 54254 RVA: 0x00541BA2 File Offset: 0x0053FDA2
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.MarshalByRefObject)]
		public Stream FileFormatMetaInfo
		{
			get
			{
				return this.m_fileFormatMetaInfo;
			}
			set
			{
				this.m_fileFormatMetaInfo = value;
			}
		}

		// Token: 0x170040AF RID: 16559
		// (get) Token: 0x0600D3EF RID: 54255 RVA: 0x00541BAB File Offset: 0x0053FDAB
		// (set) Token: 0x0600D3F0 RID: 54256 RVA: 0x00541BB3 File Offset: 0x0053FDB3
		public bool Overwrite
		{
			get
			{
				return this.m_overwrite;
			}
			set
			{
				this.m_overwrite = value;
			}
		}

		// Token: 0x170040B0 RID: 16560
		// (get) Token: 0x0600D3F1 RID: 54257 RVA: 0x00541BBC File Offset: 0x0053FDBC
		// (set) Token: 0x0600D3F2 RID: 54258 RVA: 0x00541BC4 File Offset: 0x0053FDC4
		public bool AutoCheckoutOnInvalidData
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

		// Token: 0x170040B1 RID: 16561
		// (get) Token: 0x0600D3F3 RID: 54259 RVA: 0x00541BCD File Offset: 0x0053FDCD
		// (set) Token: 0x0600D3F4 RID: 54260 RVA: 0x00541BD5 File Offset: 0x0053FDD5
		public bool CheckRequiredFields
		{
			get
			{
				return this.m_checkRequiredFields;
			}
			set
			{
				this.m_checkRequiredFields = value;
			}
		}

		// Token: 0x170040B2 RID: 16562
		// (get) Token: 0x0600D3F5 RID: 54261 RVA: 0x00541BDE File Offset: 0x0053FDDE
		// (set) Token: 0x0600D3F6 RID: 54262 RVA: 0x00541BE6 File Offset: 0x0053FDE6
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

		// Token: 0x170040B3 RID: 16563
		// (get) Token: 0x0600D3F7 RID: 54263 RVA: 0x00541BEF File Offset: 0x0053FDEF
		// (set) Token: 0x0600D3F8 RID: 54264 RVA: 0x00541BF7 File Offset: 0x0053FDF7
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

		// Token: 0x170040B4 RID: 16564
		// (get) Token: 0x0600D3F9 RID: 54265 RVA: 0x00541C00 File Offset: 0x0053FE00
		// (set) Token: 0x0600D3FA RID: 54266 RVA: 0x00541C08 File Offset: 0x0053FE08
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

		// Token: 0x170040B5 RID: 16565
		// (get) Token: 0x0600D3FB RID: 54267 RVA: 0x00541C11 File Offset: 0x0053FE11
		// (set) Token: 0x0600D3FC RID: 54268 RVA: 0x00541C19 File Offset: 0x0053FE19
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

		// Token: 0x170040B6 RID: 16566
		// (get) Token: 0x0600D3FD RID: 54269 RVA: 0x00541C22 File Offset: 0x0053FE22
		// (set) Token: 0x0600D3FE RID: 54270 RVA: 0x00541C2A File Offset: 0x0053FE2A
		public string OutETag
		{
			get
			{
				return this.m_etagNew;
			}
			internal set
			{
				this.m_etagNew = value;
			}
		}

		// Token: 0x170040B7 RID: 16567
		// (get) Token: 0x0600D3FF RID: 54271 RVA: 0x00541C33 File Offset: 0x0053FE33
		// (set) Token: 0x0600D400 RID: 54272 RVA: 0x00541C3B File Offset: 0x0053FE3B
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

		// Token: 0x170040B8 RID: 16568
		// (get) Token: 0x0600D401 RID: 54273 RVA: 0x00541C44 File Offset: 0x0053FE44
		// (set) Token: 0x0600D402 RID: 54274 RVA: 0x00541C4C File Offset: 0x0053FE4C
		internal DateTime LastModifiedTime { get; set; }

		// Token: 0x170040B9 RID: 16569
		// (get) Token: 0x0600D403 RID: 54275 RVA: 0x00541C55 File Offset: 0x0053FE55
		// (set) Token: 0x0600D404 RID: 54276 RVA: 0x00541C5D File Offset: 0x0053FE5D
		internal DateTime TimeCreated { get; set; }

		// Token: 0x170040BA RID: 16570
		// (get) Token: 0x0600D405 RID: 54277 RVA: 0x00541C66 File Offset: 0x0053FE66
		// (set) Token: 0x0600D406 RID: 54278 RVA: 0x00541C6E File Offset: 0x0053FE6E
		internal Guid BITSSessionId { get; set; }

		// Token: 0x170040BB RID: 16571
		// (get) Token: 0x0600D407 RID: 54279 RVA: 0x00541C77 File Offset: 0x0053FE77
		// (set) Token: 0x0600D408 RID: 54280 RVA: 0x00541C7F File Offset: 0x0053FE7F
		internal bool PersistBITSStreamInfo { get; set; }

		// Token: 0x170040BC RID: 16572
		// (get) Token: 0x0600D409 RID: 54281 RVA: 0x00541C88 File Offset: 0x0053FE88
		// (set) Token: 0x0600D40A RID: 54282 RVA: 0x00541C90 File Offset: 0x0053FE90
		internal SPFileBITSStreamInfo OutBITSStreamInfo { get; set; }

		// Token: 0x170040BD RID: 16573
		// (get) Token: 0x0600D40B RID: 54283 RVA: 0x00541C99 File Offset: 0x0053FE99
		// (set) Token: 0x0600D40C RID: 54284 RVA: 0x00541CA1 File Offset: 0x0053FEA1
		internal Guid OriginatorId { get; set; }

		// Token: 0x170040BE RID: 16574
		// (get) Token: 0x0600D40D RID: 54285 RVA: 0x00541CAA File Offset: 0x0053FEAA
		// (set) Token: 0x0600D40E RID: 54286 RVA: 0x00541CB2 File Offset: 0x0053FEB2
		public bool ForceRequiredCheckout { get; set; }

		// Token: 0x04008657 RID: 34391
		private bool m_overwrite;

		// Token: 0x04008658 RID: 34392
		private bool m_autoCheckoutOnInvalidData;

		// Token: 0x04008659 RID: 34393
		private bool m_checkRequiredFields;

		// Token: 0x0400865A RID: 34394
		private string m_strCheckInComment = string.Empty;

		// Token: 0x0400865B RID: 34395
		private bool m_bThrowOnVirusFound = true;

		// Token: 0x0400865C RID: 34396
		private SPVirusCheckStatus m_vcs;

		// Token: 0x0400865D RID: 34397
		private string m_strVirusCheckMessage;

		// Token: 0x0400865E RID: 34398
		private Stream m_fileFormatMetaInfo;

		// Token: 0x0400865F RID: 34399
		private TimeSpan m_lockTimeout = TimeSpan.Zero;

		// Token: 0x04008660 RID: 34400
		private string m_lockId;

		// Token: 0x04008661 RID: 34401
		private string m_etagNew;

		// Token: 0x04008662 RID: 34402
		private SPFile.SPLockType m_lockType = SPFile.SPLockType.None;

		// Token: 0x04008663 RID: 34403
		private bool m_fCreateParentFolder;

		// Token: 0x04008664 RID: 34404
		private bool m_requireWebFilePermissions = true;

		// Token: 0x04008665 RID: 34405
		private bool m_failIfRequiredCO;

		// Token: 0x04008666 RID: 34406
		private bool m_outIgnoredRequiredProperties;

		// Token: 0x04008667 RID: 34407
		private bool m_validateReqFields;

		// Token: 0x04008668 RID: 34408
		private bool m_syncUpdate;

		// Token: 0x04008669 RID: 34409
		private object m_props;

		// Token: 0x0400866A RID: 34410
		private Hashtable m_htProps;

		// Token: 0x0400866B RID: 34411
		internal static SPFileCollectionAddParameters Empty = new SPFileCollectionAddParameters();

		// Token: 0x0400866C RID: 34412
		private long m_FileSizeToSave = -1L;

		// Token: 0x0400866D RID: 34413
		private SPFileStreamManager m_spfstmmgr;
	}
}
