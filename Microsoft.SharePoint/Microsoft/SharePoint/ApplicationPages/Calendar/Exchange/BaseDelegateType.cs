using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace Microsoft.SharePoint.ApplicationPages.Calendar.Exchange
{
	// Token: 0x02000EE4 RID: 3812
	[XmlInclude(typeof(GetDelegateType))]
	[XmlType(Namespace = "http://schemas.microsoft.com/exchange/services/2006/messages")]
	[DesignerCategory("code")]
	[XmlInclude(typeof(AddDelegateType))]
	[XmlInclude(typeof(UpdateDelegateType))]
	[GeneratedCode("svcutil", "3.0.4506.648")]
	[DebuggerStepThrough]
	[XmlInclude(typeof(RemoveDelegateType))]
	[Serializable]
	public abstract class BaseDelegateType : BaseRequestType
	{
		// Token: 0x1700303E RID: 12350
		// (get) Token: 0x06009DDB RID: 40411 RVA: 0x0040C2D4 File Offset: 0x0040A4D4
		// (set) Token: 0x06009DDC RID: 40412 RVA: 0x0040C2DC File Offset: 0x0040A4DC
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

		// Token: 0x04005A49 RID: 23113
		private EmailAddressType mailboxField;
	}
}
