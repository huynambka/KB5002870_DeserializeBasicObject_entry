using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace Microsoft.SharePoint.ApplicationPages.Calendar.Exchange
{
	// Token: 0x02000E7B RID: 3707
	[DesignerCategory("code")]
	[DebuggerStepThrough]
	[XmlType(Namespace = "http://schemas.microsoft.com/exchange/services/2006/messages")]
	[XmlInclude(typeof(UpdateItemResponseMessageType))]
	[GeneratedCode("svcutil", "3.0.4506.648")]
	[Serializable]
	public class ItemInfoResponseMessageType : ResponseMessageType
	{
		// Token: 0x17002F9F RID: 12191
		// (get) Token: 0x06009C41 RID: 40001 RVA: 0x0040B565 File Offset: 0x00409765
		// (set) Token: 0x06009C42 RID: 40002 RVA: 0x0040B56D File Offset: 0x0040976D
		[XmlElement(Order = 0)]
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

		// Token: 0x04005959 RID: 22873
		private ArrayOfRealItemsType itemsField;
	}
}
