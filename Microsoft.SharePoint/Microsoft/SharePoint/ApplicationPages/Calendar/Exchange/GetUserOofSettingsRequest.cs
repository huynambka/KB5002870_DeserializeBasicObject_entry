using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace Microsoft.SharePoint.ApplicationPages.Calendar.Exchange
{
	// Token: 0x02000EEB RID: 3819
	[GeneratedCode("svcutil", "3.0.4506.648")]
	[DebuggerStepThrough]
	[DesignerCategory("code")]
	[XmlType(Namespace = "http://schemas.microsoft.com/exchange/services/2006/messages")]
	[Serializable]
	public class GetUserOofSettingsRequest : BaseRequestType
	{
		// Token: 0x1700304C RID: 12364
		// (get) Token: 0x06009DFE RID: 40446 RVA: 0x0040C3FA File Offset: 0x0040A5FA
		// (set) Token: 0x06009DFF RID: 40447 RVA: 0x0040C402 File Offset: 0x0040A602
		[XmlElement(Namespace = "http://schemas.microsoft.com/exchange/services/2006/types", Order = 0)]
		public EmailAddress Mailbox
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

		// Token: 0x04005A57 RID: 23127
		private EmailAddress mailboxField;
	}
}
