using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace Microsoft.SharePoint.ApplicationPages.Calendar.Exchange
{
	// Token: 0x02000DE1 RID: 3553
	[DebuggerStepThrough]
	[XmlType(Namespace = "http://schemas.microsoft.com/exchange/services/2006/types")]
	[DesignerCategory("code")]
	[GeneratedCode("svcutil", "3.0.4506.648")]
	[Serializable]
	public class DistinguishedFolderIdType : BaseFolderIdType
	{
		// Token: 0x17002E05 RID: 11781
		// (get) Token: 0x06009894 RID: 39060 RVA: 0x00409663 File Offset: 0x00407863
		// (set) Token: 0x06009895 RID: 39061 RVA: 0x0040966B File Offset: 0x0040786B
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

		// Token: 0x17002E06 RID: 11782
		// (get) Token: 0x06009896 RID: 39062 RVA: 0x00409674 File Offset: 0x00407874
		// (set) Token: 0x06009897 RID: 39063 RVA: 0x0040967C File Offset: 0x0040787C
		[XmlAttribute]
		public DistinguishedFolderIdNameType Id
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

		// Token: 0x17002E07 RID: 11783
		// (get) Token: 0x06009898 RID: 39064 RVA: 0x00409685 File Offset: 0x00407885
		// (set) Token: 0x06009899 RID: 39065 RVA: 0x0040968D File Offset: 0x0040788D
		[XmlAttribute]
		public string ChangeKey
		{
			get
			{
				return this.changeKeyField;
			}
			set
			{
				this.changeKeyField = value;
			}
		}

		// Token: 0x04005615 RID: 22037
		private EmailAddressType mailboxField;

		// Token: 0x04005616 RID: 22038
		private DistinguishedFolderIdNameType idField;

		// Token: 0x04005617 RID: 22039
		private string changeKeyField;
	}
}
