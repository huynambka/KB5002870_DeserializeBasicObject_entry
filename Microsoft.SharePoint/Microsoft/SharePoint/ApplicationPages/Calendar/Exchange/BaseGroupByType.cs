using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace Microsoft.SharePoint.ApplicationPages.Calendar.Exchange
{
	// Token: 0x02000ECA RID: 3786
	[XmlInclude(typeof(GroupByType))]
	[DebuggerStepThrough]
	[XmlType(Namespace = "http://schemas.microsoft.com/exchange/services/2006/types")]
	[XmlInclude(typeof(DistinguishedGroupByType))]
	[GeneratedCode("svcutil", "3.0.4506.648")]
	[DesignerCategory("code")]
	[Serializable]
	public abstract class BaseGroupByType
	{
		// Token: 0x1700301E RID: 12318
		// (get) Token: 0x06009D84 RID: 40324 RVA: 0x0040BFFC File Offset: 0x0040A1FC
		// (set) Token: 0x06009D85 RID: 40325 RVA: 0x0040C004 File Offset: 0x0040A204
		[XmlAttribute]
		public SortDirectionType Order
		{
			get
			{
				return this.orderField;
			}
			set
			{
				this.orderField = value;
			}
		}

		// Token: 0x04005A20 RID: 23072
		private SortDirectionType orderField;
	}
}
