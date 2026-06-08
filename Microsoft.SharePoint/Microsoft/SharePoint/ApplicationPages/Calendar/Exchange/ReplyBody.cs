using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Schema;
using System.Xml.Serialization;

namespace Microsoft.SharePoint.ApplicationPages.Calendar.Exchange
{
	// Token: 0x02000E86 RID: 3718
	[XmlType(Namespace = "http://schemas.microsoft.com/exchange/services/2006/types")]
	[DebuggerStepThrough]
	[GeneratedCode("svcutil", "3.0.4506.648")]
	[DesignerCategory("code")]
	[Serializable]
	public class ReplyBody
	{
		// Token: 0x17002FBA RID: 12218
		// (get) Token: 0x06009C80 RID: 40064 RVA: 0x0040B778 File Offset: 0x00409978
		// (set) Token: 0x06009C81 RID: 40065 RVA: 0x0040B780 File Offset: 0x00409980
		[XmlElement(Order = 0)]
		public string Message
		{
			get
			{
				return this.messageField;
			}
			set
			{
				this.messageField = value;
			}
		}

		// Token: 0x17002FBB RID: 12219
		// (get) Token: 0x06009C82 RID: 40066 RVA: 0x0040B789 File Offset: 0x00409989
		// (set) Token: 0x06009C83 RID: 40067 RVA: 0x0040B791 File Offset: 0x00409991
		[XmlAttribute(Form = XmlSchemaForm.Qualified, Namespace = "http://www.w3.org/XML/1998/namespace")]
		public string lang
		{
			get
			{
				return this.langField;
			}
			set
			{
				this.langField = value;
			}
		}

		// Token: 0x0400597C RID: 22908
		private string messageField;

		// Token: 0x0400597D RID: 22909
		private string langField;
	}
}
