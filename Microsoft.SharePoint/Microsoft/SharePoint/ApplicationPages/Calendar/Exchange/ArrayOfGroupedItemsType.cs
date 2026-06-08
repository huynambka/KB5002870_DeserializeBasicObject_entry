using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace Microsoft.SharePoint.ApplicationPages.Calendar.Exchange
{
	// Token: 0x02000E76 RID: 3702
	[GeneratedCode("svcutil", "3.0.4506.648")]
	[DebuggerStepThrough]
	[DesignerCategory("code")]
	[XmlType(Namespace = "http://schemas.microsoft.com/exchange/services/2006/types")]
	[Serializable]
	public class ArrayOfGroupedItemsType
	{
		// Token: 0x17002F99 RID: 12185
		// (get) Token: 0x06009C30 RID: 39984 RVA: 0x0040B4D7 File Offset: 0x004096D7
		// (set) Token: 0x06009C31 RID: 39985 RVA: 0x0040B4DF File Offset: 0x004096DF
		[XmlElement("GroupedItems", Order = 0)]
		public GroupedItemsType[] Items
		{
			get
			{
				return this.itemsField;
			}
			set
			{
				this.itemsField = value;
			}
		}

		// Token: 0x04005953 RID: 22867
		private GroupedItemsType[] itemsField;
	}
}
