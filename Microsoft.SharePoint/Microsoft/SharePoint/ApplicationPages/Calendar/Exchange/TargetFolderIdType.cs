using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace Microsoft.SharePoint.ApplicationPages.Calendar.Exchange
{
	// Token: 0x02000EE1 RID: 3809
	[XmlType(Namespace = "http://schemas.microsoft.com/exchange/services/2006/types")]
	[GeneratedCode("svcutil", "3.0.4506.648")]
	[DebuggerStepThrough]
	[DesignerCategory("code")]
	[Serializable]
	public class TargetFolderIdType
	{
		// Token: 0x1700303B RID: 12347
		// (get) Token: 0x06009DD2 RID: 40402 RVA: 0x0040C289 File Offset: 0x0040A489
		// (set) Token: 0x06009DD3 RID: 40403 RVA: 0x0040C291 File Offset: 0x0040A491
		[XmlElement("DistinguishedFolderId", typeof(DistinguishedFolderIdType), Order = 0)]
		[XmlElement("FolderId", typeof(FolderIdType), Order = 0)]
		public BaseFolderIdType Item
		{
			get
			{
				return this.itemField;
			}
			set
			{
				this.itemField = value;
			}
		}

		// Token: 0x04005A46 RID: 23110
		private BaseFolderIdType itemField;
	}
}
