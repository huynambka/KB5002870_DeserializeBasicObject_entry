using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace Microsoft.SharePoint.ApplicationPages.Calendar.Exchange
{
	// Token: 0x02000DDE RID: 3550
	[GeneratedCode("svcutil", "3.0.4506.648")]
	[XmlType(Namespace = "http://schemas.microsoft.com/exchange/services/2006/types")]
	[DesignerCategory("code")]
	[DebuggerStepThrough]
	[Serializable]
	public class MimeContentType
	{
		// Token: 0x17002E01 RID: 11777
		// (get) Token: 0x06009889 RID: 39049 RVA: 0x00409607 File Offset: 0x00407807
		// (set) Token: 0x0600988A RID: 39050 RVA: 0x0040960F File Offset: 0x0040780F
		[XmlAttribute]
		public string CharacterSet
		{
			get
			{
				return this.characterSetField;
			}
			set
			{
				this.characterSetField = value;
			}
		}

		// Token: 0x17002E02 RID: 11778
		// (get) Token: 0x0600988B RID: 39051 RVA: 0x00409618 File Offset: 0x00407818
		// (set) Token: 0x0600988C RID: 39052 RVA: 0x00409620 File Offset: 0x00407820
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

		// Token: 0x04005611 RID: 22033
		private string characterSetField;

		// Token: 0x04005612 RID: 22034
		private string valueField;
	}
}
