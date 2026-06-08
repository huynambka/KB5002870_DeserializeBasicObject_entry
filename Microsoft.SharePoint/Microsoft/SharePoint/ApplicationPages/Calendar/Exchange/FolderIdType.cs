using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace Microsoft.SharePoint.ApplicationPages.Calendar.Exchange
{
	// Token: 0x02000DE0 RID: 3552
	[XmlType(Namespace = "http://schemas.microsoft.com/exchange/services/2006/types")]
	[GeneratedCode("svcutil", "3.0.4506.648")]
	[DebuggerStepThrough]
	[DesignerCategory("code")]
	[Serializable]
	public class FolderIdType : BaseFolderIdType
	{
		// Token: 0x17002E03 RID: 11779
		// (get) Token: 0x0600988F RID: 39055 RVA: 0x00409639 File Offset: 0x00407839
		// (set) Token: 0x06009890 RID: 39056 RVA: 0x00409641 File Offset: 0x00407841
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

		// Token: 0x17002E04 RID: 11780
		// (get) Token: 0x06009891 RID: 39057 RVA: 0x0040964A File Offset: 0x0040784A
		// (set) Token: 0x06009892 RID: 39058 RVA: 0x00409652 File Offset: 0x00407852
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

		// Token: 0x04005613 RID: 22035
		private string idField;

		// Token: 0x04005614 RID: 22036
		private string changeKeyField;
	}
}
