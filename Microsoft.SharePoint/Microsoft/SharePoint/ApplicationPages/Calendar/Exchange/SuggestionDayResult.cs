using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace Microsoft.SharePoint.ApplicationPages.Calendar.Exchange
{
	// Token: 0x02000E8E RID: 3726
	[XmlType(Namespace = "http://schemas.microsoft.com/exchange/services/2006/types")]
	[GeneratedCode("svcutil", "3.0.4506.648")]
	[DebuggerStepThrough]
	[DesignerCategory("code")]
	[Serializable]
	public class SuggestionDayResult
	{
		// Token: 0x17002FC5 RID: 12229
		// (get) Token: 0x06009C9D RID: 40093 RVA: 0x0040B86B File Offset: 0x00409A6B
		// (set) Token: 0x06009C9E RID: 40094 RVA: 0x0040B873 File Offset: 0x00409A73
		[XmlElement(Order = 0)]
		public DateTime Date
		{
			get
			{
				return this.dateField;
			}
			set
			{
				this.dateField = value;
			}
		}

		// Token: 0x17002FC6 RID: 12230
		// (get) Token: 0x06009C9F RID: 40095 RVA: 0x0040B87C File Offset: 0x00409A7C
		// (set) Token: 0x06009CA0 RID: 40096 RVA: 0x0040B884 File Offset: 0x00409A84
		[XmlElement(Order = 1)]
		public SuggestionQuality DayQuality
		{
			get
			{
				return this.dayQualityField;
			}
			set
			{
				this.dayQualityField = value;
			}
		}

		// Token: 0x17002FC7 RID: 12231
		// (get) Token: 0x06009CA1 RID: 40097 RVA: 0x0040B88D File Offset: 0x00409A8D
		// (set) Token: 0x06009CA2 RID: 40098 RVA: 0x0040B895 File Offset: 0x00409A95
		[XmlArrayItem(IsNullable = false)]
		[XmlArray(Order = 2)]
		public Suggestion[] SuggestionArray
		{
			get
			{
				return this.suggestionArrayField;
			}
			set
			{
				this.suggestionArrayField = value;
			}
		}

		// Token: 0x0400598C RID: 22924
		private DateTime dateField;

		// Token: 0x0400598D RID: 22925
		private SuggestionQuality dayQualityField;

		// Token: 0x0400598E RID: 22926
		private Suggestion[] suggestionArrayField;
	}
}
