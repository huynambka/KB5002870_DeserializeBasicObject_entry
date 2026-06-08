using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace Microsoft.SharePoint.ApplicationPages.Calendar.Exchange
{
	// Token: 0x02000EDE RID: 3806
	[GeneratedCode("svcutil", "3.0.4506.648")]
	[DebuggerStepThrough]
	[DesignerCategory("code")]
	[XmlType(Namespace = "http://schemas.microsoft.com/exchange/services/2006/types")]
	[Serializable]
	public class FractionalPageViewType : BasePagingType
	{
		// Token: 0x17003037 RID: 12343
		// (get) Token: 0x06009DC8 RID: 40392 RVA: 0x0040C235 File Offset: 0x0040A435
		// (set) Token: 0x06009DC9 RID: 40393 RVA: 0x0040C23D File Offset: 0x0040A43D
		[XmlAttribute]
		public int Numerator
		{
			get
			{
				return this.numeratorField;
			}
			set
			{
				this.numeratorField = value;
			}
		}

		// Token: 0x17003038 RID: 12344
		// (get) Token: 0x06009DCA RID: 40394 RVA: 0x0040C246 File Offset: 0x0040A446
		// (set) Token: 0x06009DCB RID: 40395 RVA: 0x0040C24E File Offset: 0x0040A44E
		[XmlAttribute]
		public int Denominator
		{
			get
			{
				return this.denominatorField;
			}
			set
			{
				this.denominatorField = value;
			}
		}

		// Token: 0x04005A3F RID: 23103
		private int numeratorField;

		// Token: 0x04005A40 RID: 23104
		private int denominatorField;
	}
}
