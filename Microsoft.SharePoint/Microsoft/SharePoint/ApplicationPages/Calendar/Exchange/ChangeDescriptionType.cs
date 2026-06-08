using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace Microsoft.SharePoint.ApplicationPages.Calendar.Exchange
{
	// Token: 0x02000ECF RID: 3791
	[GeneratedCode("svcutil", "3.0.4506.648")]
	[XmlInclude(typeof(SetItemFieldType))]
	[XmlType(Namespace = "http://schemas.microsoft.com/exchange/services/2006/types")]
	[XmlInclude(typeof(DeleteFolderFieldType))]
	[XmlInclude(typeof(SetFolderFieldType))]
	[XmlInclude(typeof(ItemChangeDescriptionType))]
	[XmlInclude(typeof(AppendToFolderFieldType))]
	[XmlInclude(typeof(AppendToItemFieldType))]
	[XmlInclude(typeof(DeleteItemFieldType))]
	[DebuggerStepThrough]
	[DesignerCategory("code")]
	[XmlInclude(typeof(FolderChangeDescriptionType))]
	[Serializable]
	public abstract class ChangeDescriptionType
	{
		// Token: 0x17003024 RID: 12324
		// (get) Token: 0x06009D94 RID: 40340 RVA: 0x0040C082 File Offset: 0x0040A282
		// (set) Token: 0x06009D95 RID: 40341 RVA: 0x0040C08A File Offset: 0x0040A28A
		[XmlElement("FieldURI", typeof(PathToUnindexedFieldType), Order = 0)]
		[XmlElement("ExtendedFieldURI", typeof(PathToExtendedFieldType), Order = 0)]
		[XmlElement("IndexedFieldURI", typeof(PathToIndexedFieldType), Order = 0)]
		public BasePathToElementType Item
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

		// Token: 0x04005A28 RID: 23080
		private BasePathToElementType itemField;
	}
}
