using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace Microsoft.SharePoint.ApplicationPages.Calendar.Exchange
{
	// Token: 0x02000E0E RID: 3598
	[GeneratedCode("svcutil", "3.0.4506.648")]
	[DebuggerStepThrough]
	[DesignerCategory("code")]
	[XmlType(Namespace = "http://schemas.microsoft.com/exchange/services/2006/types")]
	[Serializable]
	public class NumberedRecurrenceRangeType : RecurrenceRangeBaseType
	{
		// Token: 0x17002EA2 RID: 11938
		// (get) Token: 0x060099ED RID: 39405 RVA: 0x0040A1C8 File Offset: 0x004083C8
		// (set) Token: 0x060099EE RID: 39406 RVA: 0x0040A1D0 File Offset: 0x004083D0
		[XmlElement(Order = 0)]
		public int NumberOfOccurrences
		{
			get
			{
				return this.numberOfOccurrencesField;
			}
			set
			{
				this.numberOfOccurrencesField = value;
			}
		}

		// Token: 0x04005727 RID: 22311
		private int numberOfOccurrencesField;
	}
}
