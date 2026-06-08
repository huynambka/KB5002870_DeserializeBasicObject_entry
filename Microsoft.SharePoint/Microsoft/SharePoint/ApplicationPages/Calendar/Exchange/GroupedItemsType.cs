using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace Microsoft.SharePoint.ApplicationPages.Calendar.Exchange
{
	// Token: 0x02000E77 RID: 3703
	[DebuggerStepThrough]
	[DesignerCategory("code")]
	[GeneratedCode("svcutil", "3.0.4506.648")]
	[XmlType(Namespace = "http://schemas.microsoft.com/exchange/services/2006/types")]
	[Serializable]
	public class GroupedItemsType
	{
		// Token: 0x17002F9A RID: 12186
		// (get) Token: 0x06009C33 RID: 39987 RVA: 0x0040B4F0 File Offset: 0x004096F0
		// (set) Token: 0x06009C34 RID: 39988 RVA: 0x0040B4F8 File Offset: 0x004096F8
		[XmlElement(Order = 0)]
		public string GroupIndex
		{
			get
			{
				return this.groupIndexField;
			}
			set
			{
				this.groupIndexField = value;
			}
		}

		// Token: 0x17002F9B RID: 12187
		// (get) Token: 0x06009C35 RID: 39989 RVA: 0x0040B501 File Offset: 0x00409701
		// (set) Token: 0x06009C36 RID: 39990 RVA: 0x0040B509 File Offset: 0x00409709
		[XmlElement(Order = 1)]
		public ArrayOfRealItemsType Items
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

		// Token: 0x04005954 RID: 22868
		private string groupIndexField;

		// Token: 0x04005955 RID: 22869
		private ArrayOfRealItemsType itemsField;
	}
}
