using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace Microsoft.SharePoint.ApplicationPages.Calendar.Exchange
{
	// Token: 0x02000DB7 RID: 3511
	[XmlType(Namespace = "http://schemas.microsoft.com/exchange/services/2006/types")]
	[GeneratedCode("svcutil", "3.0.4506.648")]
	[DebuggerStepThrough]
	[DesignerCategory("code")]
	[Serializable]
	public class DelegatePermissionsType
	{
		// Token: 0x17002D48 RID: 11592
		// (get) Token: 0x060096F7 RID: 38647 RVA: 0x004088BE File Offset: 0x00406ABE
		// (set) Token: 0x060096F8 RID: 38648 RVA: 0x004088C6 File Offset: 0x00406AC6
		[XmlElement(Order = 0)]
		public DelegateFolderPermissionLevelType CalendarFolderPermissionLevel
		{
			get
			{
				return this.calendarFolderPermissionLevelField;
			}
			set
			{
				this.calendarFolderPermissionLevelField = value;
			}
		}

		// Token: 0x17002D49 RID: 11593
		// (get) Token: 0x060096F9 RID: 38649 RVA: 0x004088CF File Offset: 0x00406ACF
		// (set) Token: 0x060096FA RID: 38650 RVA: 0x004088D7 File Offset: 0x00406AD7
		[XmlIgnore]
		public bool CalendarFolderPermissionLevelSpecified
		{
			get
			{
				return this.calendarFolderPermissionLevelFieldSpecified;
			}
			set
			{
				this.calendarFolderPermissionLevelFieldSpecified = value;
			}
		}

		// Token: 0x17002D4A RID: 11594
		// (get) Token: 0x060096FB RID: 38651 RVA: 0x004088E0 File Offset: 0x00406AE0
		// (set) Token: 0x060096FC RID: 38652 RVA: 0x004088E8 File Offset: 0x00406AE8
		[XmlElement(Order = 1)]
		public DelegateFolderPermissionLevelType TasksFolderPermissionLevel
		{
			get
			{
				return this.tasksFolderPermissionLevelField;
			}
			set
			{
				this.tasksFolderPermissionLevelField = value;
			}
		}

		// Token: 0x17002D4B RID: 11595
		// (get) Token: 0x060096FD RID: 38653 RVA: 0x004088F1 File Offset: 0x00406AF1
		// (set) Token: 0x060096FE RID: 38654 RVA: 0x004088F9 File Offset: 0x00406AF9
		[XmlIgnore]
		public bool TasksFolderPermissionLevelSpecified
		{
			get
			{
				return this.tasksFolderPermissionLevelFieldSpecified;
			}
			set
			{
				this.tasksFolderPermissionLevelFieldSpecified = value;
			}
		}

		// Token: 0x17002D4C RID: 11596
		// (get) Token: 0x060096FF RID: 38655 RVA: 0x00408902 File Offset: 0x00406B02
		// (set) Token: 0x06009700 RID: 38656 RVA: 0x0040890A File Offset: 0x00406B0A
		[XmlElement(Order = 2)]
		public DelegateFolderPermissionLevelType InboxFolderPermissionLevel
		{
			get
			{
				return this.inboxFolderPermissionLevelField;
			}
			set
			{
				this.inboxFolderPermissionLevelField = value;
			}
		}

		// Token: 0x17002D4D RID: 11597
		// (get) Token: 0x06009701 RID: 38657 RVA: 0x00408913 File Offset: 0x00406B13
		// (set) Token: 0x06009702 RID: 38658 RVA: 0x0040891B File Offset: 0x00406B1B
		[XmlIgnore]
		public bool InboxFolderPermissionLevelSpecified
		{
			get
			{
				return this.inboxFolderPermissionLevelFieldSpecified;
			}
			set
			{
				this.inboxFolderPermissionLevelFieldSpecified = value;
			}
		}

		// Token: 0x17002D4E RID: 11598
		// (get) Token: 0x06009703 RID: 38659 RVA: 0x00408924 File Offset: 0x00406B24
		// (set) Token: 0x06009704 RID: 38660 RVA: 0x0040892C File Offset: 0x00406B2C
		[XmlElement(Order = 3)]
		public DelegateFolderPermissionLevelType ContactsFolderPermissionLevel
		{
			get
			{
				return this.contactsFolderPermissionLevelField;
			}
			set
			{
				this.contactsFolderPermissionLevelField = value;
			}
		}

		// Token: 0x17002D4F RID: 11599
		// (get) Token: 0x06009705 RID: 38661 RVA: 0x00408935 File Offset: 0x00406B35
		// (set) Token: 0x06009706 RID: 38662 RVA: 0x0040893D File Offset: 0x00406B3D
		[XmlIgnore]
		public bool ContactsFolderPermissionLevelSpecified
		{
			get
			{
				return this.contactsFolderPermissionLevelFieldSpecified;
			}
			set
			{
				this.contactsFolderPermissionLevelFieldSpecified = value;
			}
		}

		// Token: 0x17002D50 RID: 11600
		// (get) Token: 0x06009707 RID: 38663 RVA: 0x00408946 File Offset: 0x00406B46
		// (set) Token: 0x06009708 RID: 38664 RVA: 0x0040894E File Offset: 0x00406B4E
		[XmlElement(Order = 4)]
		public DelegateFolderPermissionLevelType NotesFolderPermissionLevel
		{
			get
			{
				return this.notesFolderPermissionLevelField;
			}
			set
			{
				this.notesFolderPermissionLevelField = value;
			}
		}

		// Token: 0x17002D51 RID: 11601
		// (get) Token: 0x06009709 RID: 38665 RVA: 0x00408957 File Offset: 0x00406B57
		// (set) Token: 0x0600970A RID: 38666 RVA: 0x0040895F File Offset: 0x00406B5F
		[XmlIgnore]
		public bool NotesFolderPermissionLevelSpecified
		{
			get
			{
				return this.notesFolderPermissionLevelFieldSpecified;
			}
			set
			{
				this.notesFolderPermissionLevelFieldSpecified = value;
			}
		}

		// Token: 0x17002D52 RID: 11602
		// (get) Token: 0x0600970B RID: 38667 RVA: 0x00408968 File Offset: 0x00406B68
		// (set) Token: 0x0600970C RID: 38668 RVA: 0x00408970 File Offset: 0x00406B70
		[XmlElement(Order = 5)]
		public DelegateFolderPermissionLevelType JournalFolderPermissionLevel
		{
			get
			{
				return this.journalFolderPermissionLevelField;
			}
			set
			{
				this.journalFolderPermissionLevelField = value;
			}
		}

		// Token: 0x17002D53 RID: 11603
		// (get) Token: 0x0600970D RID: 38669 RVA: 0x00408979 File Offset: 0x00406B79
		// (set) Token: 0x0600970E RID: 38670 RVA: 0x00408981 File Offset: 0x00406B81
		[XmlIgnore]
		public bool JournalFolderPermissionLevelSpecified
		{
			get
			{
				return this.journalFolderPermissionLevelFieldSpecified;
			}
			set
			{
				this.journalFolderPermissionLevelFieldSpecified = value;
			}
		}

		// Token: 0x0400552F RID: 21807
		private DelegateFolderPermissionLevelType calendarFolderPermissionLevelField;

		// Token: 0x04005530 RID: 21808
		private bool calendarFolderPermissionLevelFieldSpecified;

		// Token: 0x04005531 RID: 21809
		private DelegateFolderPermissionLevelType tasksFolderPermissionLevelField;

		// Token: 0x04005532 RID: 21810
		private bool tasksFolderPermissionLevelFieldSpecified;

		// Token: 0x04005533 RID: 21811
		private DelegateFolderPermissionLevelType inboxFolderPermissionLevelField;

		// Token: 0x04005534 RID: 21812
		private bool inboxFolderPermissionLevelFieldSpecified;

		// Token: 0x04005535 RID: 21813
		private DelegateFolderPermissionLevelType contactsFolderPermissionLevelField;

		// Token: 0x04005536 RID: 21814
		private bool contactsFolderPermissionLevelFieldSpecified;

		// Token: 0x04005537 RID: 21815
		private DelegateFolderPermissionLevelType notesFolderPermissionLevelField;

		// Token: 0x04005538 RID: 21816
		private bool notesFolderPermissionLevelFieldSpecified;

		// Token: 0x04005539 RID: 21817
		private DelegateFolderPermissionLevelType journalFolderPermissionLevelField;

		// Token: 0x0400553A RID: 21818
		private bool journalFolderPermissionLevelFieldSpecified;
	}
}
