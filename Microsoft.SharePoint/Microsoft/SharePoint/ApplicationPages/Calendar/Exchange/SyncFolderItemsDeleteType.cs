using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace Microsoft.SharePoint.ApplicationPages.Calendar.Exchange
{
	// Token: 0x02000E36 RID: 3638
	[XmlType(Namespace = "http://schemas.microsoft.com/exchange/services/2006/types")]
	[DesignerCategory("code")]
	[GeneratedCode("svcutil", "3.0.4506.648")]
	[DebuggerStepThrough]
	[Serializable]
	public class SyncFolderItemsDeleteType
	{
		// Token: 0x17002EFD RID: 12029
		// (get) Token: 0x06009AC3 RID: 39619 RVA: 0x0040A8D3 File Offset: 0x00408AD3
		// (set) Token: 0x06009AC4 RID: 39620 RVA: 0x0040A8DB File Offset: 0x00408ADB
		[XmlElement(Order = 0)]
		public ItemIdType ItemId
		{
			get
			{
				return this.itemIdField;
			}
			set
			{
				this.itemIdField = value;
			}
		}

		// Token: 0x04005870 RID: 22640
		private ItemIdType itemIdField;
	}
}
