using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace Microsoft.SharePoint.ApplicationPages.Calendar.Exchange
{
	// Token: 0x02000E33 RID: 3635
	[XmlType(Namespace = "http://schemas.microsoft.com/exchange/services/2006/types")]
	[DebuggerStepThrough]
	[DesignerCategory("code")]
	[GeneratedCode("svcutil", "3.0.4506.648")]
	[Serializable]
	public class NonEmptyArrayOfPropertyValuesType
	{
		// Token: 0x17002EF2 RID: 12018
		// (get) Token: 0x06009AAA RID: 39594 RVA: 0x0040A800 File Offset: 0x00408A00
		// (set) Token: 0x06009AAB RID: 39595 RVA: 0x0040A808 File Offset: 0x00408A08
		[XmlElement("Value", Order = 0)]
		public string[] Items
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

		// Token: 0x04005865 RID: 22629
		private string[] itemsField;
	}
}
