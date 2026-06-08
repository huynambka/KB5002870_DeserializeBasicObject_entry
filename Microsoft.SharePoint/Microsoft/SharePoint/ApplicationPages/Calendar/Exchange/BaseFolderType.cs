using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace Microsoft.SharePoint.ApplicationPages.Calendar.Exchange
{
	// Token: 0x02000E3C RID: 3644
	[GeneratedCode("svcutil", "3.0.4506.648")]
	[XmlType(Namespace = "http://schemas.microsoft.com/exchange/services/2006/types")]
	[XmlInclude(typeof(TasksFolderType))]
	[XmlInclude(typeof(ContactsFolderType))]
	[DesignerCategory("code")]
	[XmlInclude(typeof(FolderType))]
	[XmlInclude(typeof(CalendarFolderType))]
	[XmlInclude(typeof(SearchFolderType))]
	[DebuggerStepThrough]
	[Serializable]
	public abstract class BaseFolderType
	{
		// Token: 0x17002F07 RID: 12039
		// (get) Token: 0x06009ADC RID: 39644 RVA: 0x0040A9A5 File Offset: 0x00408BA5
		// (set) Token: 0x06009ADD RID: 39645 RVA: 0x0040A9AD File Offset: 0x00408BAD
		[XmlElement(Order = 0)]
		public FolderIdType FolderId
		{
			get
			{
				return this.folderIdField;
			}
			set
			{
				this.folderIdField = value;
			}
		}

		// Token: 0x17002F08 RID: 12040
		// (get) Token: 0x06009ADE RID: 39646 RVA: 0x0040A9B6 File Offset: 0x00408BB6
		// (set) Token: 0x06009ADF RID: 39647 RVA: 0x0040A9BE File Offset: 0x00408BBE
		[XmlElement(Order = 1)]
		public FolderIdType ParentFolderId
		{
			get
			{
				return this.parentFolderIdField;
			}
			set
			{
				this.parentFolderIdField = value;
			}
		}

		// Token: 0x17002F09 RID: 12041
		// (get) Token: 0x06009AE0 RID: 39648 RVA: 0x0040A9C7 File Offset: 0x00408BC7
		// (set) Token: 0x06009AE1 RID: 39649 RVA: 0x0040A9CF File Offset: 0x00408BCF
		[XmlElement(Order = 2)]
		public string FolderClass
		{
			get
			{
				return this.folderClassField;
			}
			set
			{
				this.folderClassField = value;
			}
		}

		// Token: 0x17002F0A RID: 12042
		// (get) Token: 0x06009AE2 RID: 39650 RVA: 0x0040A9D8 File Offset: 0x00408BD8
		// (set) Token: 0x06009AE3 RID: 39651 RVA: 0x0040A9E0 File Offset: 0x00408BE0
		[XmlElement(Order = 3)]
		public string DisplayName
		{
			get
			{
				return this.displayNameField;
			}
			set
			{
				this.displayNameField = value;
			}
		}

		// Token: 0x17002F0B RID: 12043
		// (get) Token: 0x06009AE4 RID: 39652 RVA: 0x0040A9E9 File Offset: 0x00408BE9
		// (set) Token: 0x06009AE5 RID: 39653 RVA: 0x0040A9F1 File Offset: 0x00408BF1
		[XmlElement(Order = 4)]
		public int TotalCount
		{
			get
			{
				return this.totalCountField;
			}
			set
			{
				this.totalCountField = value;
			}
		}

		// Token: 0x17002F0C RID: 12044
		// (get) Token: 0x06009AE6 RID: 39654 RVA: 0x0040A9FA File Offset: 0x00408BFA
		// (set) Token: 0x06009AE7 RID: 39655 RVA: 0x0040AA02 File Offset: 0x00408C02
		[XmlIgnore]
		public bool TotalCountSpecified
		{
			get
			{
				return this.totalCountFieldSpecified;
			}
			set
			{
				this.totalCountFieldSpecified = value;
			}
		}

		// Token: 0x17002F0D RID: 12045
		// (get) Token: 0x06009AE8 RID: 39656 RVA: 0x0040AA0B File Offset: 0x00408C0B
		// (set) Token: 0x06009AE9 RID: 39657 RVA: 0x0040AA13 File Offset: 0x00408C13
		[XmlElement(Order = 5)]
		public int ChildFolderCount
		{
			get
			{
				return this.childFolderCountField;
			}
			set
			{
				this.childFolderCountField = value;
			}
		}

		// Token: 0x17002F0E RID: 12046
		// (get) Token: 0x06009AEA RID: 39658 RVA: 0x0040AA1C File Offset: 0x00408C1C
		// (set) Token: 0x06009AEB RID: 39659 RVA: 0x0040AA24 File Offset: 0x00408C24
		[XmlIgnore]
		public bool ChildFolderCountSpecified
		{
			get
			{
				return this.childFolderCountFieldSpecified;
			}
			set
			{
				this.childFolderCountFieldSpecified = value;
			}
		}

		// Token: 0x17002F0F RID: 12047
		// (get) Token: 0x06009AEC RID: 39660 RVA: 0x0040AA2D File Offset: 0x00408C2D
		// (set) Token: 0x06009AED RID: 39661 RVA: 0x0040AA35 File Offset: 0x00408C35
		[XmlElement("ExtendedProperty", Order = 6)]
		public ExtendedPropertyType[] ExtendedProperty
		{
			get
			{
				return this.extendedPropertyField;
			}
			set
			{
				this.extendedPropertyField = value;
			}
		}

		// Token: 0x17002F10 RID: 12048
		// (get) Token: 0x06009AEE RID: 39662 RVA: 0x0040AA3E File Offset: 0x00408C3E
		// (set) Token: 0x06009AEF RID: 39663 RVA: 0x0040AA46 File Offset: 0x00408C46
		[XmlElement(Order = 7)]
		public ManagedFolderInformationType ManagedFolderInformation
		{
			get
			{
				return this.managedFolderInformationField;
			}
			set
			{
				this.managedFolderInformationField = value;
			}
		}

		// Token: 0x17002F11 RID: 12049
		// (get) Token: 0x06009AF0 RID: 39664 RVA: 0x0040AA4F File Offset: 0x00408C4F
		// (set) Token: 0x06009AF1 RID: 39665 RVA: 0x0040AA57 File Offset: 0x00408C57
		[XmlElement(Order = 8)]
		public EffectiveRightsType EffectiveRights
		{
			get
			{
				return this.effectiveRightsField;
			}
			set
			{
				this.effectiveRightsField = value;
			}
		}

		// Token: 0x0400587F RID: 22655
		private FolderIdType folderIdField;

		// Token: 0x04005880 RID: 22656
		private FolderIdType parentFolderIdField;

		// Token: 0x04005881 RID: 22657
		private string folderClassField;

		// Token: 0x04005882 RID: 22658
		private string displayNameField;

		// Token: 0x04005883 RID: 22659
		private int totalCountField;

		// Token: 0x04005884 RID: 22660
		private bool totalCountFieldSpecified;

		// Token: 0x04005885 RID: 22661
		private int childFolderCountField;

		// Token: 0x04005886 RID: 22662
		private bool childFolderCountFieldSpecified;

		// Token: 0x04005887 RID: 22663
		private ExtendedPropertyType[] extendedPropertyField;

		// Token: 0x04005888 RID: 22664
		private ManagedFolderInformationType managedFolderInformationField;

		// Token: 0x04005889 RID: 22665
		private EffectiveRightsType effectiveRightsField;
	}
}
