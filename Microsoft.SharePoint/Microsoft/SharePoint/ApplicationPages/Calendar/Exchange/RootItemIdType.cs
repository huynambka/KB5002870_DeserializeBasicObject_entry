using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace Microsoft.SharePoint.ApplicationPages.Calendar.Exchange
{
	// Token: 0x02000DD4 RID: 3540
	[DebuggerStepThrough]
	[GeneratedCode("svcutil", "3.0.4506.648")]
	[XmlType(Namespace = "http://schemas.microsoft.com/exchange/services/2006/types")]
	[DesignerCategory("code")]
	[Serializable]
	public class RootItemIdType : BaseItemIdType
	{
		// Token: 0x17002DE0 RID: 11744
		// (get) Token: 0x0600983D RID: 38973 RVA: 0x00409386 File Offset: 0x00407586
		// (set) Token: 0x0600983E RID: 38974 RVA: 0x0040938E File Offset: 0x0040758E
		[XmlAttribute]
		public string RootItemId
		{
			get
			{
				return this.rootItemIdField;
			}
			set
			{
				this.rootItemIdField = value;
			}
		}

		// Token: 0x17002DE1 RID: 11745
		// (get) Token: 0x0600983F RID: 38975 RVA: 0x00409397 File Offset: 0x00407597
		// (set) Token: 0x06009840 RID: 38976 RVA: 0x0040939F File Offset: 0x0040759F
		[XmlAttribute]
		public string RootItemChangeKey
		{
			get
			{
				return this.rootItemChangeKeyField;
			}
			set
			{
				this.rootItemChangeKeyField = value;
			}
		}

		// Token: 0x040055F0 RID: 22000
		private string rootItemIdField;

		// Token: 0x040055F1 RID: 22001
		private string rootItemChangeKeyField;
	}
}
