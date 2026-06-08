using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace Microsoft.SharePoint.ApplicationPages.Calendar.Exchange
{
	// Token: 0x02000E47 RID: 3655
	[XmlType(Namespace = "http://schemas.microsoft.com/exchange/services/2006/types")]
	[GeneratedCode("svcutil", "3.0.4506.648")]
	[DesignerCategory("code")]
	[DebuggerStepThrough]
	[Serializable]
	public class ManagedFolderInformationType
	{
		// Token: 0x17002F2A RID: 12074
		// (get) Token: 0x06009B28 RID: 39720 RVA: 0x0040AC28 File Offset: 0x00408E28
		// (set) Token: 0x06009B29 RID: 39721 RVA: 0x0040AC30 File Offset: 0x00408E30
		[XmlElement(Order = 0)]
		public bool CanDelete
		{
			get
			{
				return this.canDeleteField;
			}
			set
			{
				this.canDeleteField = value;
			}
		}

		// Token: 0x17002F2B RID: 12075
		// (get) Token: 0x06009B2A RID: 39722 RVA: 0x0040AC39 File Offset: 0x00408E39
		// (set) Token: 0x06009B2B RID: 39723 RVA: 0x0040AC41 File Offset: 0x00408E41
		[XmlIgnore]
		public bool CanDeleteSpecified
		{
			get
			{
				return this.canDeleteFieldSpecified;
			}
			set
			{
				this.canDeleteFieldSpecified = value;
			}
		}

		// Token: 0x17002F2C RID: 12076
		// (get) Token: 0x06009B2C RID: 39724 RVA: 0x0040AC4A File Offset: 0x00408E4A
		// (set) Token: 0x06009B2D RID: 39725 RVA: 0x0040AC52 File Offset: 0x00408E52
		[XmlElement(Order = 1)]
		public bool CanRenameOrMove
		{
			get
			{
				return this.canRenameOrMoveField;
			}
			set
			{
				this.canRenameOrMoveField = value;
			}
		}

		// Token: 0x17002F2D RID: 12077
		// (get) Token: 0x06009B2E RID: 39726 RVA: 0x0040AC5B File Offset: 0x00408E5B
		// (set) Token: 0x06009B2F RID: 39727 RVA: 0x0040AC63 File Offset: 0x00408E63
		[XmlIgnore]
		public bool CanRenameOrMoveSpecified
		{
			get
			{
				return this.canRenameOrMoveFieldSpecified;
			}
			set
			{
				this.canRenameOrMoveFieldSpecified = value;
			}
		}

		// Token: 0x17002F2E RID: 12078
		// (get) Token: 0x06009B30 RID: 39728 RVA: 0x0040AC6C File Offset: 0x00408E6C
		// (set) Token: 0x06009B31 RID: 39729 RVA: 0x0040AC74 File Offset: 0x00408E74
		[XmlElement(Order = 2)]
		public bool MustDisplayComment
		{
			get
			{
				return this.mustDisplayCommentField;
			}
			set
			{
				this.mustDisplayCommentField = value;
			}
		}

		// Token: 0x17002F2F RID: 12079
		// (get) Token: 0x06009B32 RID: 39730 RVA: 0x0040AC7D File Offset: 0x00408E7D
		// (set) Token: 0x06009B33 RID: 39731 RVA: 0x0040AC85 File Offset: 0x00408E85
		[XmlIgnore]
		public bool MustDisplayCommentSpecified
		{
			get
			{
				return this.mustDisplayCommentFieldSpecified;
			}
			set
			{
				this.mustDisplayCommentFieldSpecified = value;
			}
		}

		// Token: 0x17002F30 RID: 12080
		// (get) Token: 0x06009B34 RID: 39732 RVA: 0x0040AC8E File Offset: 0x00408E8E
		// (set) Token: 0x06009B35 RID: 39733 RVA: 0x0040AC96 File Offset: 0x00408E96
		[XmlElement(Order = 3)]
		public bool HasQuota
		{
			get
			{
				return this.hasQuotaField;
			}
			set
			{
				this.hasQuotaField = value;
			}
		}

		// Token: 0x17002F31 RID: 12081
		// (get) Token: 0x06009B36 RID: 39734 RVA: 0x0040AC9F File Offset: 0x00408E9F
		// (set) Token: 0x06009B37 RID: 39735 RVA: 0x0040ACA7 File Offset: 0x00408EA7
		[XmlIgnore]
		public bool HasQuotaSpecified
		{
			get
			{
				return this.hasQuotaFieldSpecified;
			}
			set
			{
				this.hasQuotaFieldSpecified = value;
			}
		}

		// Token: 0x17002F32 RID: 12082
		// (get) Token: 0x06009B38 RID: 39736 RVA: 0x0040ACB0 File Offset: 0x00408EB0
		// (set) Token: 0x06009B39 RID: 39737 RVA: 0x0040ACB8 File Offset: 0x00408EB8
		[XmlElement(Order = 4)]
		public bool IsManagedFoldersRoot
		{
			get
			{
				return this.isManagedFoldersRootField;
			}
			set
			{
				this.isManagedFoldersRootField = value;
			}
		}

		// Token: 0x17002F33 RID: 12083
		// (get) Token: 0x06009B3A RID: 39738 RVA: 0x0040ACC1 File Offset: 0x00408EC1
		// (set) Token: 0x06009B3B RID: 39739 RVA: 0x0040ACC9 File Offset: 0x00408EC9
		[XmlIgnore]
		public bool IsManagedFoldersRootSpecified
		{
			get
			{
				return this.isManagedFoldersRootFieldSpecified;
			}
			set
			{
				this.isManagedFoldersRootFieldSpecified = value;
			}
		}

		// Token: 0x17002F34 RID: 12084
		// (get) Token: 0x06009B3C RID: 39740 RVA: 0x0040ACD2 File Offset: 0x00408ED2
		// (set) Token: 0x06009B3D RID: 39741 RVA: 0x0040ACDA File Offset: 0x00408EDA
		[XmlElement(Order = 5)]
		public string ManagedFolderId
		{
			get
			{
				return this.managedFolderIdField;
			}
			set
			{
				this.managedFolderIdField = value;
			}
		}

		// Token: 0x17002F35 RID: 12085
		// (get) Token: 0x06009B3E RID: 39742 RVA: 0x0040ACE3 File Offset: 0x00408EE3
		// (set) Token: 0x06009B3F RID: 39743 RVA: 0x0040ACEB File Offset: 0x00408EEB
		[XmlElement(Order = 6)]
		public string Comment
		{
			get
			{
				return this.commentField;
			}
			set
			{
				this.commentField = value;
			}
		}

		// Token: 0x17002F36 RID: 12086
		// (get) Token: 0x06009B40 RID: 39744 RVA: 0x0040ACF4 File Offset: 0x00408EF4
		// (set) Token: 0x06009B41 RID: 39745 RVA: 0x0040ACFC File Offset: 0x00408EFC
		[XmlElement(Order = 7)]
		public int StorageQuota
		{
			get
			{
				return this.storageQuotaField;
			}
			set
			{
				this.storageQuotaField = value;
			}
		}

		// Token: 0x17002F37 RID: 12087
		// (get) Token: 0x06009B42 RID: 39746 RVA: 0x0040AD05 File Offset: 0x00408F05
		// (set) Token: 0x06009B43 RID: 39747 RVA: 0x0040AD0D File Offset: 0x00408F0D
		[XmlIgnore]
		public bool StorageQuotaSpecified
		{
			get
			{
				return this.storageQuotaFieldSpecified;
			}
			set
			{
				this.storageQuotaFieldSpecified = value;
			}
		}

		// Token: 0x17002F38 RID: 12088
		// (get) Token: 0x06009B44 RID: 39748 RVA: 0x0040AD16 File Offset: 0x00408F16
		// (set) Token: 0x06009B45 RID: 39749 RVA: 0x0040AD1E File Offset: 0x00408F1E
		[XmlElement(Order = 8)]
		public int FolderSize
		{
			get
			{
				return this.folderSizeField;
			}
			set
			{
				this.folderSizeField = value;
			}
		}

		// Token: 0x17002F39 RID: 12089
		// (get) Token: 0x06009B46 RID: 39750 RVA: 0x0040AD27 File Offset: 0x00408F27
		// (set) Token: 0x06009B47 RID: 39751 RVA: 0x0040AD2F File Offset: 0x00408F2F
		[XmlIgnore]
		public bool FolderSizeSpecified
		{
			get
			{
				return this.folderSizeFieldSpecified;
			}
			set
			{
				this.folderSizeFieldSpecified = value;
			}
		}

		// Token: 0x17002F3A RID: 12090
		// (get) Token: 0x06009B48 RID: 39752 RVA: 0x0040AD38 File Offset: 0x00408F38
		// (set) Token: 0x06009B49 RID: 39753 RVA: 0x0040AD40 File Offset: 0x00408F40
		[XmlElement(Order = 9)]
		public string HomePage
		{
			get
			{
				return this.homePageField;
			}
			set
			{
				this.homePageField = value;
			}
		}

		// Token: 0x040058C6 RID: 22726
		private bool canDeleteField;

		// Token: 0x040058C7 RID: 22727
		private bool canDeleteFieldSpecified;

		// Token: 0x040058C8 RID: 22728
		private bool canRenameOrMoveField;

		// Token: 0x040058C9 RID: 22729
		private bool canRenameOrMoveFieldSpecified;

		// Token: 0x040058CA RID: 22730
		private bool mustDisplayCommentField;

		// Token: 0x040058CB RID: 22731
		private bool mustDisplayCommentFieldSpecified;

		// Token: 0x040058CC RID: 22732
		private bool hasQuotaField;

		// Token: 0x040058CD RID: 22733
		private bool hasQuotaFieldSpecified;

		// Token: 0x040058CE RID: 22734
		private bool isManagedFoldersRootField;

		// Token: 0x040058CF RID: 22735
		private bool isManagedFoldersRootFieldSpecified;

		// Token: 0x040058D0 RID: 22736
		private string managedFolderIdField;

		// Token: 0x040058D1 RID: 22737
		private string commentField;

		// Token: 0x040058D2 RID: 22738
		private int storageQuotaField;

		// Token: 0x040058D3 RID: 22739
		private bool storageQuotaFieldSpecified;

		// Token: 0x040058D4 RID: 22740
		private int folderSizeField;

		// Token: 0x040058D5 RID: 22741
		private bool folderSizeFieldSpecified;

		// Token: 0x040058D6 RID: 22742
		private string homePageField;
	}
}
