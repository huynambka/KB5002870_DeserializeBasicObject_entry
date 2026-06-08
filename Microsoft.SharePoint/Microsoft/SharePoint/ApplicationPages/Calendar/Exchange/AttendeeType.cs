using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace Microsoft.SharePoint.ApplicationPages.Calendar.Exchange
{
	// Token: 0x02000DD7 RID: 3543
	[GeneratedCode("svcutil", "3.0.4506.648")]
	[DesignerCategory("code")]
	[XmlType(Namespace = "http://schemas.microsoft.com/exchange/services/2006/types")]
	[DebuggerStepThrough]
	[Serializable]
	public class AttendeeType
	{
		// Token: 0x17002DE5 RID: 11749
		// (get) Token: 0x0600984A RID: 38986 RVA: 0x004093F3 File Offset: 0x004075F3
		// (set) Token: 0x0600984B RID: 38987 RVA: 0x004093FB File Offset: 0x004075FB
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

		// Token: 0x17002DE6 RID: 11750
		// (get) Token: 0x0600984C RID: 38988 RVA: 0x00409404 File Offset: 0x00407604
		// (set) Token: 0x0600984D RID: 38989 RVA: 0x0040940C File Offset: 0x0040760C
		[XmlElement(Order = 1)]
		public ResponseTypeType ResponseType
		{
			get
			{
				return this.responseTypeField;
			}
			set
			{
				this.responseTypeField = value;
			}
		}

		// Token: 0x17002DE7 RID: 11751
		// (get) Token: 0x0600984E RID: 38990 RVA: 0x00409415 File Offset: 0x00407615
		// (set) Token: 0x0600984F RID: 38991 RVA: 0x0040941D File Offset: 0x0040761D
		[XmlIgnore]
		public bool ResponseTypeSpecified
		{
			get
			{
				return this.responseTypeFieldSpecified;
			}
			set
			{
				this.responseTypeFieldSpecified = value;
			}
		}

		// Token: 0x17002DE8 RID: 11752
		// (get) Token: 0x06009850 RID: 38992 RVA: 0x00409426 File Offset: 0x00407626
		// (set) Token: 0x06009851 RID: 38993 RVA: 0x0040942E File Offset: 0x0040762E
		[XmlElement(Order = 2)]
		public DateTime LastResponseTime
		{
			get
			{
				return this.lastResponseTimeField;
			}
			set
			{
				this.lastResponseTimeField = value;
			}
		}

		// Token: 0x17002DE9 RID: 11753
		// (get) Token: 0x06009852 RID: 38994 RVA: 0x00409437 File Offset: 0x00407637
		// (set) Token: 0x06009853 RID: 38995 RVA: 0x0040943F File Offset: 0x0040763F
		[XmlIgnore]
		public bool LastResponseTimeSpecified
		{
			get
			{
				return this.lastResponseTimeFieldSpecified;
			}
			set
			{
				this.lastResponseTimeFieldSpecified = value;
			}
		}

		// Token: 0x040055F5 RID: 22005
		private EmailAddressType mailboxField;

		// Token: 0x040055F6 RID: 22006
		private ResponseTypeType responseTypeField;

		// Token: 0x040055F7 RID: 22007
		private bool responseTypeFieldSpecified;

		// Token: 0x040055F8 RID: 22008
		private DateTime lastResponseTimeField;

		// Token: 0x040055F9 RID: 22009
		private bool lastResponseTimeFieldSpecified;
	}
}
