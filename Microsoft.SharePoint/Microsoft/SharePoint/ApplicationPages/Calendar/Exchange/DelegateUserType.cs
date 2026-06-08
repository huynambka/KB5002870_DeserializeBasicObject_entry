using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace Microsoft.SharePoint.ApplicationPages.Calendar.Exchange
{
	// Token: 0x02000DB4 RID: 3508
	[XmlType(Namespace = "http://schemas.microsoft.com/exchange/services/2006/types")]
	[DesignerCategory("code")]
	[GeneratedCode("svcutil", "3.0.4506.648")]
	[DebuggerStepThrough]
	[Serializable]
	public class DelegateUserType
	{
		// Token: 0x17002D3D RID: 11581
		// (get) Token: 0x060096DF RID: 38623 RVA: 0x004087F3 File Offset: 0x004069F3
		// (set) Token: 0x060096E0 RID: 38624 RVA: 0x004087FB File Offset: 0x004069FB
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

		// Token: 0x17002D3E RID: 11582
		// (get) Token: 0x060096E1 RID: 38625 RVA: 0x00408804 File Offset: 0x00406A04
		// (set) Token: 0x060096E2 RID: 38626 RVA: 0x0040880C File Offset: 0x00406A0C
		[XmlElement(Order = 1)]
		public DelegatePermissionsType DelegatePermissions
		{
			get
			{
				return this.delegatePermissionsField;
			}
			set
			{
				this.delegatePermissionsField = value;
			}
		}

		// Token: 0x17002D3F RID: 11583
		// (get) Token: 0x060096E3 RID: 38627 RVA: 0x00408815 File Offset: 0x00406A15
		// (set) Token: 0x060096E4 RID: 38628 RVA: 0x0040881D File Offset: 0x00406A1D
		[XmlElement(Order = 2)]
		public bool ReceiveCopiesOfMeetingMessages
		{
			get
			{
				return this.receiveCopiesOfMeetingMessagesField;
			}
			set
			{
				this.receiveCopiesOfMeetingMessagesField = value;
			}
		}

		// Token: 0x17002D40 RID: 11584
		// (get) Token: 0x060096E5 RID: 38629 RVA: 0x00408826 File Offset: 0x00406A26
		// (set) Token: 0x060096E6 RID: 38630 RVA: 0x0040882E File Offset: 0x00406A2E
		[XmlIgnore]
		public bool ReceiveCopiesOfMeetingMessagesSpecified
		{
			get
			{
				return this.receiveCopiesOfMeetingMessagesFieldSpecified;
			}
			set
			{
				this.receiveCopiesOfMeetingMessagesFieldSpecified = value;
			}
		}

		// Token: 0x17002D41 RID: 11585
		// (get) Token: 0x060096E7 RID: 38631 RVA: 0x00408837 File Offset: 0x00406A37
		// (set) Token: 0x060096E8 RID: 38632 RVA: 0x0040883F File Offset: 0x00406A3F
		[XmlElement(Order = 3)]
		public bool ViewPrivateItems
		{
			get
			{
				return this.viewPrivateItemsField;
			}
			set
			{
				this.viewPrivateItemsField = value;
			}
		}

		// Token: 0x17002D42 RID: 11586
		// (get) Token: 0x060096E9 RID: 38633 RVA: 0x00408848 File Offset: 0x00406A48
		// (set) Token: 0x060096EA RID: 38634 RVA: 0x00408850 File Offset: 0x00406A50
		[XmlIgnore]
		public bool ViewPrivateItemsSpecified
		{
			get
			{
				return this.viewPrivateItemsFieldSpecified;
			}
			set
			{
				this.viewPrivateItemsFieldSpecified = value;
			}
		}

		// Token: 0x04005521 RID: 21793
		private UserIdType userIdField;

		// Token: 0x04005522 RID: 21794
		private DelegatePermissionsType delegatePermissionsField;

		// Token: 0x04005523 RID: 21795
		private bool receiveCopiesOfMeetingMessagesField;

		// Token: 0x04005524 RID: 21796
		private bool receiveCopiesOfMeetingMessagesFieldSpecified;

		// Token: 0x04005525 RID: 21797
		private bool viewPrivateItemsField;

		// Token: 0x04005526 RID: 21798
		private bool viewPrivateItemsFieldSpecified;
	}
}
