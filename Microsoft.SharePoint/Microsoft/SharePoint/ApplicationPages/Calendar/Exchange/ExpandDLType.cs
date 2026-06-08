using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace Microsoft.SharePoint.ApplicationPages.Calendar.Exchange
{
	// Token: 0x02000EF3 RID: 3827
	[DebuggerStepThrough]
	[DesignerCategory("code")]
	[XmlType(Namespace = "http://schemas.microsoft.com/exchange/services/2006/messages")]
	[GeneratedCode("svcutil", "3.0.4506.648")]
	[Serializable]
	public class ExpandDLType : BaseRequestType
	{
		// Token: 0x1700305F RID: 12383
		// (get) Token: 0x06009E2C RID: 40492 RVA: 0x0040C57D File Offset: 0x0040A77D
		// (set) Token: 0x06009E2D RID: 40493 RVA: 0x0040C585 File Offset: 0x0040A785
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

		// Token: 0x04005A6A RID: 23146
		private EmailAddressType mailboxField;
	}
}
