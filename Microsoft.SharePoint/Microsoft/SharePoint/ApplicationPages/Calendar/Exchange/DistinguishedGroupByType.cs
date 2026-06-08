using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace Microsoft.SharePoint.ApplicationPages.Calendar.Exchange
{
	// Token: 0x02000ECB RID: 3787
	[GeneratedCode("svcutil", "3.0.4506.648")]
	[DebuggerStepThrough]
	[DesignerCategory("code")]
	[XmlType(Namespace = "http://schemas.microsoft.com/exchange/services/2006/types")]
	[Serializable]
	public class DistinguishedGroupByType : BaseGroupByType
	{
		// Token: 0x1700301F RID: 12319
		// (get) Token: 0x06009D87 RID: 40327 RVA: 0x0040C015 File Offset: 0x0040A215
		// (set) Token: 0x06009D88 RID: 40328 RVA: 0x0040C01D File Offset: 0x0040A21D
		[XmlElement(Order = 0)]
		public StandardGroupByType StandardGroupBy
		{
			get
			{
				return this.standardGroupByField;
			}
			set
			{
				this.standardGroupByField = value;
			}
		}

		// Token: 0x04005A21 RID: 23073
		private StandardGroupByType standardGroupByField;
	}
}
