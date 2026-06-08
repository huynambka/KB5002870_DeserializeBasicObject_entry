using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace Microsoft.SharePoint.ApplicationPages.Calendar.Exchange
{
	// Token: 0x02000E3F RID: 3647
	[XmlInclude(typeof(PermissionType))]
	[DesignerCategory("code")]
	[XmlType(Namespace = "http://schemas.microsoft.com/exchange/services/2006/types")]
	[XmlInclude(typeof(CalendarPermissionType))]
	[GeneratedCode("svcutil", "3.0.4506.648")]
	[DebuggerStepThrough]
	[Serializable]
	public abstract class BasePermissionType
	{
		// Token: 0x17002F15 RID: 12053
		// (get) Token: 0x06009AFB RID: 39675 RVA: 0x0040AAAB File Offset: 0x00408CAB
		// (set) Token: 0x06009AFC RID: 39676 RVA: 0x0040AAB3 File Offset: 0x00408CB3
		[XmlElement(Order = 0)]
		public UserIdType UserId
		{
			get
			{
				return this.userIdField;
			}
			set
			{
				this.userIdField = value;
			}
		}

		// Token: 0x17002F16 RID: 12054
		// (get) Token: 0x06009AFD RID: 39677 RVA: 0x0040AABC File Offset: 0x00408CBC
		// (set) Token: 0x06009AFE RID: 39678 RVA: 0x0040AAC4 File Offset: 0x00408CC4
		[XmlElement(Order = 1)]
		public bool CanCreateItems
		{
			get
			{
				return this.canCreateItemsField;
			}
			set
			{
				this.canCreateItemsField = value;
			}
		}

		// Token: 0x17002F17 RID: 12055
		// (get) Token: 0x06009AFF RID: 39679 RVA: 0x0040AACD File Offset: 0x00408CCD
		// (set) Token: 0x06009B00 RID: 39680 RVA: 0x0040AAD5 File Offset: 0x00408CD5
		[XmlIgnore]
		public bool CanCreateItemsSpecified
		{
			get
			{
				return this.canCreateItemsFieldSpecified;
			}
			set
			{
				this.canCreateItemsFieldSpecified = value;
			}
		}

		// Token: 0x17002F18 RID: 12056
		// (get) Token: 0x06009B01 RID: 39681 RVA: 0x0040AADE File Offset: 0x00408CDE
		// (set) Token: 0x06009B02 RID: 39682 RVA: 0x0040AAE6 File Offset: 0x00408CE6
		[XmlElement(Order = 2)]
		public bool CanCreateSubFolders
		{
			get
			{
				return this.canCreateSubFoldersField;
			}
			set
			{
				this.canCreateSubFoldersField = value;
			}
		}

		// Token: 0x17002F19 RID: 12057
		// (get) Token: 0x06009B03 RID: 39683 RVA: 0x0040AAEF File Offset: 0x00408CEF
		// (set) Token: 0x06009B04 RID: 39684 RVA: 0x0040AAF7 File Offset: 0x00408CF7
		[XmlIgnore]
		public bool CanCreateSubFoldersSpecified
		{
			get
			{
				return this.canCreateSubFoldersFieldSpecified;
			}
			set
			{
				this.canCreateSubFoldersFieldSpecified = value;
			}
		}

		// Token: 0x17002F1A RID: 12058
		// (get) Token: 0x06009B05 RID: 39685 RVA: 0x0040AB00 File Offset: 0x00408D00
		// (set) Token: 0x06009B06 RID: 39686 RVA: 0x0040AB08 File Offset: 0x00408D08
		[XmlElement(Order = 3)]
		public bool IsFolderOwner
		{
			get
			{
				return this.isFolderOwnerField;
			}
			set
			{
				this.isFolderOwnerField = value;
			}
		}

		// Token: 0x17002F1B RID: 12059
		// (get) Token: 0x06009B07 RID: 39687 RVA: 0x0040AB11 File Offset: 0x00408D11
		// (set) Token: 0x06009B08 RID: 39688 RVA: 0x0040AB19 File Offset: 0x00408D19
		[XmlIgnore]
		public bool IsFolderOwnerSpecified
		{
			get
			{
				return this.isFolderOwnerFieldSpecified;
			}
			set
			{
				this.isFolderOwnerFieldSpecified = value;
			}
		}

		// Token: 0x17002F1C RID: 12060
		// (get) Token: 0x06009B09 RID: 39689 RVA: 0x0040AB22 File Offset: 0x00408D22
		// (set) Token: 0x06009B0A RID: 39690 RVA: 0x0040AB2A File Offset: 0x00408D2A
		[XmlElement(Order = 4)]
		public bool IsFolderVisible
		{
			get
			{
				return this.isFolderVisibleField;
			}
			set
			{
				this.isFolderVisibleField = value;
			}
		}

		// Token: 0x17002F1D RID: 12061
		// (get) Token: 0x06009B0B RID: 39691 RVA: 0x0040AB33 File Offset: 0x00408D33
		// (set) Token: 0x06009B0C RID: 39692 RVA: 0x0040AB3B File Offset: 0x00408D3B
		[XmlIgnore]
		public bool IsFolderVisibleSpecified
		{
			get
			{
				return this.isFolderVisibleFieldSpecified;
			}
			set
			{
				this.isFolderVisibleFieldSpecified = value;
			}
		}

		// Token: 0x17002F1E RID: 12062
		// (get) Token: 0x06009B0D RID: 39693 RVA: 0x0040AB44 File Offset: 0x00408D44
		// (set) Token: 0x06009B0E RID: 39694 RVA: 0x0040AB4C File Offset: 0x00408D4C
		[XmlElement(Order = 5)]
		public bool IsFolderContact
		{
			get
			{
				return this.isFolderContactField;
			}
			set
			{
				this.isFolderContactField = value;
			}
		}

		// Token: 0x17002F1F RID: 12063
		// (get) Token: 0x06009B0F RID: 39695 RVA: 0x0040AB55 File Offset: 0x00408D55
		// (set) Token: 0x06009B10 RID: 39696 RVA: 0x0040AB5D File Offset: 0x00408D5D
		[XmlIgnore]
		public bool IsFolderContactSpecified
		{
			get
			{
				return this.isFolderContactFieldSpecified;
			}
			set
			{
				this.isFolderContactFieldSpecified = value;
			}
		}

		// Token: 0x17002F20 RID: 12064
		// (get) Token: 0x06009B11 RID: 39697 RVA: 0x0040AB66 File Offset: 0x00408D66
		// (set) Token: 0x06009B12 RID: 39698 RVA: 0x0040AB6E File Offset: 0x00408D6E
		[XmlElement(Order = 6)]
		public PermissionActionType EditItems
		{
			get
			{
				return this.editItemsField;
			}
			set
			{
				this.editItemsField = value;
			}
		}

		// Token: 0x17002F21 RID: 12065
		// (get) Token: 0x06009B13 RID: 39699 RVA: 0x0040AB77 File Offset: 0x00408D77
		// (set) Token: 0x06009B14 RID: 39700 RVA: 0x0040AB7F File Offset: 0x00408D7F
		[XmlIgnore]
		public bool EditItemsSpecified
		{
			get
			{
				return this.editItemsFieldSpecified;
			}
			set
			{
				this.editItemsFieldSpecified = value;
			}
		}

		// Token: 0x17002F22 RID: 12066
		// (get) Token: 0x06009B15 RID: 39701 RVA: 0x0040AB88 File Offset: 0x00408D88
		// (set) Token: 0x06009B16 RID: 39702 RVA: 0x0040AB90 File Offset: 0x00408D90
		[XmlElement(Order = 7)]
		public PermissionActionType DeleteItems
		{
			get
			{
				return this.deleteItemsField;
			}
			set
			{
				this.deleteItemsField = value;
			}
		}

		// Token: 0x17002F23 RID: 12067
		// (get) Token: 0x06009B17 RID: 39703 RVA: 0x0040AB99 File Offset: 0x00408D99
		// (set) Token: 0x06009B18 RID: 39704 RVA: 0x0040ABA1 File Offset: 0x00408DA1
		[XmlIgnore]
		public bool DeleteItemsSpecified
		{
			get
			{
				return this.deleteItemsFieldSpecified;
			}
			set
			{
				this.deleteItemsFieldSpecified = value;
			}
		}

		// Token: 0x0400588D RID: 22669
		private UserIdType userIdField;

		// Token: 0x0400588E RID: 22670
		private bool canCreateItemsField;

		// Token: 0x0400588F RID: 22671
		private bool canCreateItemsFieldSpecified;

		// Token: 0x04005890 RID: 22672
		private bool canCreateSubFoldersField;

		// Token: 0x04005891 RID: 22673
		private bool canCreateSubFoldersFieldSpecified;

		// Token: 0x04005892 RID: 22674
		private bool isFolderOwnerField;

		// Token: 0x04005893 RID: 22675
		private bool isFolderOwnerFieldSpecified;

		// Token: 0x04005894 RID: 22676
		private bool isFolderVisibleField;

		// Token: 0x04005895 RID: 22677
		private bool isFolderVisibleFieldSpecified;

		// Token: 0x04005896 RID: 22678
		private bool isFolderContactField;

		// Token: 0x04005897 RID: 22679
		private bool isFolderContactFieldSpecified;

		// Token: 0x04005898 RID: 22680
		private PermissionActionType editItemsField;

		// Token: 0x04005899 RID: 22681
		private bool editItemsFieldSpecified;

		// Token: 0x0400589A RID: 22682
		private PermissionActionType deleteItemsField;

		// Token: 0x0400589B RID: 22683
		private bool deleteItemsFieldSpecified;
	}
}
