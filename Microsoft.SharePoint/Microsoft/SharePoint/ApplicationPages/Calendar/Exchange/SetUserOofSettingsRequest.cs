using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace Microsoft.SharePoint.ApplicationPages.Calendar.Exchange
{
	// Token: 0x02000EEA RID: 3818
	[GeneratedCode("svcutil", "3.0.4506.648")]
	[DebuggerStepThrough]
	[XmlType(Namespace = "http://schemas.microsoft.com/exchange/services/2006/messages")]
	[DesignerCategory("code")]
	[Serializable]
	public class SetUserOofSettingsRequest : BaseRequestType
	{
		// Token: 0x1700304A RID: 12362
		// (get) Token: 0x06009DF9 RID: 40441 RVA: 0x0040C3D0 File Offset: 0x0040A5D0
		// (set) Token: 0x06009DFA RID: 40442 RVA: 0x0040C3D8 File Offset: 0x0040A5D8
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

		// Token: 0x1700304B RID: 12363
		// (get) Token: 0x06009DFB RID: 40443 RVA: 0x0040C3E1 File Offset: 0x0040A5E1
		// (set) Token: 0x06009DFC RID: 40444 RVA: 0x0040C3E9 File Offset: 0x0040A5E9
		[XmlElement(Namespace = "http://schemas.microsoft.com/exchange/services/2006/types", Order = 1)]
		public UserOofSettings UserOofSettings
		{
			get
			{
				return this.userOofSettingsField;
			}
			set
			{
				this.userOofSettingsField = value;
			}
		}

		// Token: 0x04005A55 RID: 23125
		private EmailAddress mailboxField;

		// Token: 0x04005A56 RID: 23126
		private UserOofSettings userOofSettingsField;
	}
}
