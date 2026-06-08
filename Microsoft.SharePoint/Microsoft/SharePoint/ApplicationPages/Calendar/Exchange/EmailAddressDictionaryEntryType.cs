using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace Microsoft.SharePoint.ApplicationPages.Calendar.Exchange
{
	// Token: 0x02000DEC RID: 3564
	[DesignerCategory("code")]
	[DebuggerStepThrough]
	[XmlType(Namespace = "http://schemas.microsoft.com/exchange/services/2006/types")]
	[GeneratedCode("svcutil", "3.0.4506.648")]
	[Serializable]
	public class EmailAddressDictionaryEntryType
	{
		// Token: 0x17002E3E RID: 11838
		// (get) Token: 0x0600990D RID: 39181 RVA: 0x00409A64 File Offset: 0x00407C64
		// (set) Token: 0x0600990E RID: 39182 RVA: 0x00409A6C File Offset: 0x00407C6C
		[XmlAttribute]
		public EmailAddressKeyType Key
		{
			get
			{
				return this.keyField;
			}
			set
			{
				this.keyField = value;
			}
		}

		// Token: 0x17002E3F RID: 11839
		// (get) Token: 0x0600990F RID: 39183 RVA: 0x00409A75 File Offset: 0x00407C75
		// (set) Token: 0x06009910 RID: 39184 RVA: 0x00409A7D File Offset: 0x00407C7D
		[XmlText]
		public string Value
		{
			get
			{
				return this.valueField;
			}
			set
			{
				this.valueField = value;
			}
		}

		// Token: 0x04005675 RID: 22133
		private EmailAddressKeyType keyField;

		// Token: 0x04005676 RID: 22134
		private string valueField;
	}
}
