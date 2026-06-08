using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace Microsoft.SharePoint.ApplicationPages.Calendar.Exchange
{
	// Token: 0x02000E37 RID: 3639
	[XmlType(Namespace = "http://schemas.microsoft.com/exchange/services/2006/types")]
	[DebuggerStepThrough]
	[DesignerCategory("code")]
	[GeneratedCode("svcutil", "3.0.4506.648")]
	[Serializable]
	public class SyncFolderItemsReadFlagType
	{
		// Token: 0x17002EFE RID: 12030
		// (get) Token: 0x06009AC6 RID: 39622 RVA: 0x0040A8EC File Offset: 0x00408AEC
		// (set) Token: 0x06009AC7 RID: 39623 RVA: 0x0040A8F4 File Offset: 0x00408AF4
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

		// Token: 0x17002EFF RID: 12031
		// (get) Token: 0x06009AC8 RID: 39624 RVA: 0x0040A8FD File Offset: 0x00408AFD
		// (set) Token: 0x06009AC9 RID: 39625 RVA: 0x0040A905 File Offset: 0x00408B05
		[XmlElement(Order = 1)]
		public bool IsRead
		{
			get
			{
				return this.isReadField;
			}
			set
			{
				this.isReadField = value;
			}
		}

		// Token: 0x04005871 RID: 22641
		private ItemIdType itemIdField;

		// Token: 0x04005872 RID: 22642
		private bool isReadField;
	}
}
