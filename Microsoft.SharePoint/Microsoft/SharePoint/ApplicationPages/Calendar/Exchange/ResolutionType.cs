using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace Microsoft.SharePoint.ApplicationPages.Calendar.Exchange
{
	// Token: 0x02000E73 RID: 3699
	[GeneratedCode("svcutil", "3.0.4506.648")]
	[DebuggerStepThrough]
	[DesignerCategory("code")]
	[XmlType(Namespace = "http://schemas.microsoft.com/exchange/services/2006/types")]
	[Serializable]
	public class ResolutionType
	{
		// Token: 0x17002F8B RID: 12171
		// (get) Token: 0x06009C11 RID: 39953 RVA: 0x0040B3D1 File Offset: 0x004095D1
		// (set) Token: 0x06009C12 RID: 39954 RVA: 0x0040B3D9 File Offset: 0x004095D9
		[XmlElement(Order = 0)]
		public EmailAddressType Mailbox
		{
			get
			{
				return this.mailboxField;
			}
			set
			{
				this.mailboxField = value;
			}
		}

		// Token: 0x17002F8C RID: 12172
		// (get) Token: 0x06009C13 RID: 39955 RVA: 0x0040B3E2 File Offset: 0x004095E2
		// (set) Token: 0x06009C14 RID: 39956 RVA: 0x0040B3EA File Offset: 0x004095EA
		[XmlElement(Order = 1)]
		public ContactItemType Contact
		{
			get
			{
				return this.contactField;
			}
			set
			{
				this.contactField = value;
			}
		}

		// Token: 0x04005945 RID: 22853
		private EmailAddressType mailboxField;

		// Token: 0x04005946 RID: 22854
		private ContactItemType contactField;
	}
}
