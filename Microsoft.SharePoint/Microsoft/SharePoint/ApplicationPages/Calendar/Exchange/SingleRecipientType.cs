using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace Microsoft.SharePoint.ApplicationPages.Calendar.Exchange
{
	// Token: 0x02000DCC RID: 3532
	[DebuggerStepThrough]
	[XmlType(Namespace = "http://schemas.microsoft.com/exchange/services/2006/types")]
	[GeneratedCode("svcutil", "3.0.4506.648")]
	[DesignerCategory("code")]
	[Serializable]
	public class SingleRecipientType
	{
		// Token: 0x17002DD2 RID: 11730
		// (get) Token: 0x0600981A RID: 38938 RVA: 0x00409260 File Offset: 0x00407460
		// (set) Token: 0x0600981B RID: 38939 RVA: 0x00409268 File Offset: 0x00407468
		[XmlElement("Mailbox", Order = 0)]
		public EmailAddressType Item
		{
			get
			{
				return this.itemField;
			}
			set
			{
				this.itemField = value;
			}
		}

		// Token: 0x040055DC RID: 21980
		private EmailAddressType itemField;
	}
}
