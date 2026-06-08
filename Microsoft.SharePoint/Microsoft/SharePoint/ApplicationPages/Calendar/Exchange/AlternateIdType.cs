using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace Microsoft.SharePoint.ApplicationPages.Calendar.Exchange
{
	// Token: 0x02000DC3 RID: 3523
	[DebuggerStepThrough]
	[GeneratedCode("svcutil", "3.0.4506.648")]
	[DesignerCategory("code")]
	[XmlType(Namespace = "http://schemas.microsoft.com/exchange/services/2006/types")]
	[Serializable]
	public class AlternateIdType : AlternateIdBaseType
	{
		// Token: 0x17002D5A RID: 11610
		// (get) Token: 0x06009724 RID: 38692 RVA: 0x00408A38 File Offset: 0x00406C38
		// (set) Token: 0x06009725 RID: 38693 RVA: 0x00408A40 File Offset: 0x00406C40
		[XmlAttribute]
		public string Id
		{
			get
			{
				return this.idField;
			}
			set
			{
				this.idField = value;
			}
		}

		// Token: 0x17002D5B RID: 11611
		// (get) Token: 0x06009726 RID: 38694 RVA: 0x00408A49 File Offset: 0x00406C49
		// (set) Token: 0x06009727 RID: 38695 RVA: 0x00408A51 File Offset: 0x00406C51
		[XmlAttribute]
		public string Mailbox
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

		// Token: 0x04005552 RID: 21842
		private string idField;

		// Token: 0x04005553 RID: 21843
		private string mailboxField;
	}
}
