using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace Microsoft.SharePoint.ApplicationPages.Calendar.Exchange
{
	// Token: 0x02000EDD RID: 3805
	[GeneratedCode("svcutil", "3.0.4506.648")]
	[DesignerCategory("code")]
	[XmlType(Namespace = "http://schemas.microsoft.com/exchange/services/2006/types")]
	[DebuggerStepThrough]
	[Serializable]
	public class CalendarViewType : BasePagingType
	{
		// Token: 0x17003035 RID: 12341
		// (get) Token: 0x06009DC3 RID: 40387 RVA: 0x0040C20B File Offset: 0x0040A40B
		// (set) Token: 0x06009DC4 RID: 40388 RVA: 0x0040C213 File Offset: 0x0040A413
		[XmlAttribute]
		public DateTime StartDate
		{
			get
			{
				return this.startDateField;
			}
			set
			{
				this.startDateField = value;
			}
		}

		// Token: 0x17003036 RID: 12342
		// (get) Token: 0x06009DC5 RID: 40389 RVA: 0x0040C21C File Offset: 0x0040A41C
		// (set) Token: 0x06009DC6 RID: 40390 RVA: 0x0040C224 File Offset: 0x0040A424
		[XmlAttribute]
		public DateTime EndDate
		{
			get
			{
				return this.endDateField;
			}
			set
			{
				this.endDateField = value;
			}
		}

		// Token: 0x04005A3D RID: 23101
		private DateTime startDateField;

		// Token: 0x04005A3E RID: 23102
		private DateTime endDateField;
	}
}
