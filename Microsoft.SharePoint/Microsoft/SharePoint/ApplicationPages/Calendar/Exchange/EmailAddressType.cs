using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace Microsoft.SharePoint.ApplicationPages.Calendar.Exchange
{
	// Token: 0x02000DCE RID: 3534
	[GeneratedCode("svcutil", "3.0.4506.648")]
	[XmlType(Namespace = "http://schemas.microsoft.com/exchange/services/2006/types")]
	[DesignerCategory("code")]
	[DebuggerStepThrough]
	[Serializable]
	public class EmailAddressType : BaseEmailAddressType
	{
		// Token: 0x17002DD3 RID: 11731
		// (get) Token: 0x0600981E RID: 38942 RVA: 0x00409281 File Offset: 0x00407481
		// (set) Token: 0x0600981F RID: 38943 RVA: 0x00409289 File Offset: 0x00407489
		[XmlElement(Order = 0)]
		public string Name
		{
			get
			{
				return this.nameField;
			}
			set
			{
				this.nameField = value;
			}
		}

		// Token: 0x17002DD4 RID: 11732
		// (get) Token: 0x06009820 RID: 38944 RVA: 0x00409292 File Offset: 0x00407492
		// (set) Token: 0x06009821 RID: 38945 RVA: 0x0040929A File Offset: 0x0040749A
		[XmlElement(Order = 1)]
		public string EmailAddress
		{
			get
			{
				return this.emailAddressField;
			}
			set
			{
				this.emailAddressField = value;
			}
		}

		// Token: 0x17002DD5 RID: 11733
		// (get) Token: 0x06009822 RID: 38946 RVA: 0x004092A3 File Offset: 0x004074A3
		// (set) Token: 0x06009823 RID: 38947 RVA: 0x004092AB File Offset: 0x004074AB
		[XmlElement(Order = 2)]
		public string RoutingType
		{
			get
			{
				return this.routingTypeField;
			}
			set
			{
				this.routingTypeField = value;
			}
		}

		// Token: 0x17002DD6 RID: 11734
		// (get) Token: 0x06009824 RID: 38948 RVA: 0x004092B4 File Offset: 0x004074B4
		// (set) Token: 0x06009825 RID: 38949 RVA: 0x004092BC File Offset: 0x004074BC
		[XmlElement(Order = 3)]
		public MailboxTypeType MailboxType
		{
			get
			{
				return this.mailboxTypeField;
			}
			set
			{
				this.mailboxTypeField = value;
			}
		}

		// Token: 0x17002DD7 RID: 11735
		// (get) Token: 0x06009826 RID: 38950 RVA: 0x004092C5 File Offset: 0x004074C5
		// (set) Token: 0x06009827 RID: 38951 RVA: 0x004092CD File Offset: 0x004074CD
		[XmlIgnore]
		public bool MailboxTypeSpecified
		{
			get
			{
				return this.mailboxTypeFieldSpecified;
			}
			set
			{
				this.mailboxTypeFieldSpecified = value;
			}
		}

		// Token: 0x17002DD8 RID: 11736
		// (get) Token: 0x06009828 RID: 38952 RVA: 0x004092D6 File Offset: 0x004074D6
		// (set) Token: 0x06009829 RID: 38953 RVA: 0x004092DE File Offset: 0x004074DE
		[XmlElement(Order = 4)]
		public ItemIdType ItemId
		{
			get
			{
				return this.itemIdField;
			}
			set
			{
				this.itemIdField = value;
			}
		}

		// Token: 0x040055DD RID: 21981
		private string nameField;

		// Token: 0x040055DE RID: 21982
		private string emailAddressField;

		// Token: 0x040055DF RID: 21983
		private string routingTypeField;

		// Token: 0x040055E0 RID: 21984
		private MailboxTypeType mailboxTypeField;

		// Token: 0x040055E1 RID: 21985
		private bool mailboxTypeFieldSpecified;

		// Token: 0x040055E2 RID: 21986
		private ItemIdType itemIdField;
	}
}
