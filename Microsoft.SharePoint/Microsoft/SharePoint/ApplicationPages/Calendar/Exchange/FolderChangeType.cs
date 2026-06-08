using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace Microsoft.SharePoint.ApplicationPages.Calendar.Exchange
{
	// Token: 0x02000EDA RID: 3802
	[DesignerCategory("code")]
	[GeneratedCode("svcutil", "3.0.4506.648")]
	[DebuggerStepThrough]
	[XmlType(Namespace = "http://schemas.microsoft.com/exchange/services/2006/types")]
	[Serializable]
	public class FolderChangeType
	{
		// Token: 0x1700302F RID: 12335
		// (get) Token: 0x06009DB4 RID: 40372 RVA: 0x0040C18D File Offset: 0x0040A38D
		// (set) Token: 0x06009DB5 RID: 40373 RVA: 0x0040C195 File Offset: 0x0040A395
		[XmlElement("FolderId", typeof(FolderIdType), Order = 0)]
		[XmlElement("DistinguishedFolderId", typeof(DistinguishedFolderIdType), Order = 0)]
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

		// Token: 0x17003030 RID: 12336
		// (get) Token: 0x06009DB6 RID: 40374 RVA: 0x0040C19E File Offset: 0x0040A39E
		// (set) Token: 0x06009DB7 RID: 40375 RVA: 0x0040C1A6 File Offset: 0x0040A3A6
		[XmlArrayItem("AppendToFolderField", typeof(AppendToFolderFieldType), IsNullable = false)]
		[XmlArrayItem("DeleteFolderField", typeof(DeleteFolderFieldType), IsNullable = false)]
		[XmlArrayItem("SetFolderField", typeof(SetFolderFieldType), IsNullable = false)]
		[XmlArray(Order = 1)]
		public FolderChangeDescriptionType[] Updates
		{
			get
			{
				return this.updatesField;
			}
			set
			{
				this.updatesField = value;
			}
		}

		// Token: 0x04005A37 RID: 23095
		private BaseFolderIdType itemField;

		// Token: 0x04005A38 RID: 23096
		private FolderChangeDescriptionType[] updatesField;
	}
}
