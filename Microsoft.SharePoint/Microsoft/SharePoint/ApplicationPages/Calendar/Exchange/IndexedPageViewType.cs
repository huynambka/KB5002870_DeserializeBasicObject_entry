using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace Microsoft.SharePoint.ApplicationPages.Calendar.Exchange
{
	// Token: 0x02000EDF RID: 3807
	[XmlType(Namespace = "http://schemas.microsoft.com/exchange/services/2006/types")]
	[GeneratedCode("svcutil", "3.0.4506.648")]
	[DebuggerStepThrough]
	[DesignerCategory("code")]
	[Serializable]
	public class IndexedPageViewType : BasePagingType
	{
		// Token: 0x17003039 RID: 12345
		// (get) Token: 0x06009DCD RID: 40397 RVA: 0x0040C25F File Offset: 0x0040A45F
		// (set) Token: 0x06009DCE RID: 40398 RVA: 0x0040C267 File Offset: 0x0040A467
		[XmlAttribute]
		public int Offset
		{
			get
			{
				return this.offsetField;
			}
			set
			{
				this.offsetField = value;
			}
		}

		// Token: 0x1700303A RID: 12346
		// (get) Token: 0x06009DCF RID: 40399 RVA: 0x0040C270 File Offset: 0x0040A470
		// (set) Token: 0x06009DD0 RID: 40400 RVA: 0x0040C278 File Offset: 0x0040A478
		[XmlAttribute]
		public IndexBasePointType BasePoint
		{
			get
			{
				return this.basePointField;
			}
			set
			{
				this.basePointField = value;
			}
		}

		// Token: 0x04005A41 RID: 23105
		private int offsetField;

		// Token: 0x04005A42 RID: 23106
		private IndexBasePointType basePointField;
	}
}
