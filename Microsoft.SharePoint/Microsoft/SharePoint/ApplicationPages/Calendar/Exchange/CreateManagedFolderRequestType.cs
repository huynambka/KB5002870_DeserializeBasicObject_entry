using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace Microsoft.SharePoint.ApplicationPages.Calendar.Exchange
{
	// Token: 0x02000EF2 RID: 3826
	[GeneratedCode("svcutil", "3.0.4506.648")]
	[DesignerCategory("code")]
	[XmlType(Namespace = "http://schemas.microsoft.com/exchange/services/2006/messages")]
	[DebuggerStepThrough]
	[Serializable]
	public class CreateManagedFolderRequestType : BaseRequestType
	{
		// Token: 0x1700305D RID: 12381
		// (get) Token: 0x06009E27 RID: 40487 RVA: 0x0040C553 File Offset: 0x0040A753
		// (set) Token: 0x06009E28 RID: 40488 RVA: 0x0040C55B File Offset: 0x0040A75B
		[XmlArray(Order = 0)]
		[XmlArrayItem("FolderName", Namespace = "http://schemas.microsoft.com/exchange/services/2006/types", IsNullable = false)]
		public string[] FolderNames
		{
			get
			{
				return this.folderNamesField;
			}
			set
			{
				this.folderNamesField = value;
			}
		}

		// Token: 0x1700305E RID: 12382
		// (get) Token: 0x06009E29 RID: 40489 RVA: 0x0040C564 File Offset: 0x0040A764
		// (set) Token: 0x06009E2A RID: 40490 RVA: 0x0040C56C File Offset: 0x0040A76C
		[XmlElement(Order = 1)]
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

		// Token: 0x04005A68 RID: 23144
		private string[] folderNamesField;

		// Token: 0x04005A69 RID: 23145
		private EmailAddressType mailboxField;
	}
}
