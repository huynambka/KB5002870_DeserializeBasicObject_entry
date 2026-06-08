using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace Microsoft.SharePoint.ApplicationPages.Calendar.Exchange
{
	// Token: 0x02000DF3 RID: 3571
	[GeneratedCode("svcutil", "3.0.4506.648")]
	[DebuggerStepThrough]
	[XmlType(Namespace = "http://schemas.microsoft.com/exchange/services/2006/types")]
	[DesignerCategory("code")]
	[Serializable]
	public class ImAddressDictionaryEntryType
	{
		// Token: 0x17002E48 RID: 11848
		// (get) Token: 0x06009924 RID: 39204 RVA: 0x00409B26 File Offset: 0x00407D26
		// (set) Token: 0x06009925 RID: 39205 RVA: 0x00409B2E File Offset: 0x00407D2E
		[XmlAttribute]
		public ImAddressKeyType Key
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

		// Token: 0x17002E49 RID: 11849
		// (get) Token: 0x06009926 RID: 39206 RVA: 0x00409B37 File Offset: 0x00407D37
		// (set) Token: 0x06009927 RID: 39207 RVA: 0x00409B3F File Offset: 0x00407D3F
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

		// Token: 0x0400569E RID: 22174
		private ImAddressKeyType keyField;

		// Token: 0x0400569F RID: 22175
		private string valueField;
	}
}
