using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace Microsoft.SharePoint.ApplicationPages.Calendar.Exchange
{
	// Token: 0x02000EBC RID: 3772
	[DebuggerStepThrough]
	[DesignerCategory("code")]
	[XmlType(Namespace = "http://schemas.microsoft.com/exchange/services/2006/types")]
	[GeneratedCode("svcutil", "3.0.4506.648")]
	[Serializable]
	public class FreeBusyViewOptionsType
	{
		// Token: 0x17003003 RID: 12291
		// (get) Token: 0x06009D45 RID: 40261 RVA: 0x0040BDE9 File Offset: 0x00409FE9
		// (set) Token: 0x06009D46 RID: 40262 RVA: 0x0040BDF1 File Offset: 0x00409FF1
		[XmlElement(Order = 0)]
		public Duration TimeWindow
		{
			get
			{
				return this.timeWindowField;
			}
			set
			{
				this.timeWindowField = value;
			}
		}

		// Token: 0x17003004 RID: 12292
		// (get) Token: 0x06009D47 RID: 40263 RVA: 0x0040BDFA File Offset: 0x00409FFA
		// (set) Token: 0x06009D48 RID: 40264 RVA: 0x0040BE02 File Offset: 0x0040A002
		[XmlElement(Order = 1)]
		public int MergedFreeBusyIntervalInMinutes
		{
			get
			{
				return this.mergedFreeBusyIntervalInMinutesField;
			}
			set
			{
				this.mergedFreeBusyIntervalInMinutesField = value;
			}
		}

		// Token: 0x17003005 RID: 12293
		// (get) Token: 0x06009D49 RID: 40265 RVA: 0x0040BE0B File Offset: 0x0040A00B
		// (set) Token: 0x06009D4A RID: 40266 RVA: 0x0040BE13 File Offset: 0x0040A013
		[XmlIgnore]
		public bool MergedFreeBusyIntervalInMinutesSpecified
		{
			get
			{
				return this.mergedFreeBusyIntervalInMinutesFieldSpecified;
			}
			set
			{
				this.mergedFreeBusyIntervalInMinutesFieldSpecified = value;
			}
		}

		// Token: 0x17003006 RID: 12294
		// (get) Token: 0x06009D4B RID: 40267 RVA: 0x0040BE1C File Offset: 0x0040A01C
		// (set) Token: 0x06009D4C RID: 40268 RVA: 0x0040BE24 File Offset: 0x0040A024
		[XmlElement(Order = 2)]
		public FreeBusyViewType RequestedView
		{
			get
			{
				return this.requestedViewField;
			}
			set
			{
				this.requestedViewField = value;
			}
		}

		// Token: 0x17003007 RID: 12295
		// (get) Token: 0x06009D4D RID: 40269 RVA: 0x0040BE2D File Offset: 0x0040A02D
		// (set) Token: 0x06009D4E RID: 40270 RVA: 0x0040BE35 File Offset: 0x0040A035
		[XmlIgnore]
		public bool RequestedViewSpecified
		{
			get
			{
				return this.requestedViewFieldSpecified;
			}
			set
			{
				this.requestedViewFieldSpecified = value;
			}
		}

		// Token: 0x040059EE RID: 23022
		private Duration timeWindowField;

		// Token: 0x040059EF RID: 23023
		private int mergedFreeBusyIntervalInMinutesField;

		// Token: 0x040059F0 RID: 23024
		private bool mergedFreeBusyIntervalInMinutesFieldSpecified;

		// Token: 0x040059F1 RID: 23025
		private FreeBusyViewType requestedViewField;

		// Token: 0x040059F2 RID: 23026
		private bool requestedViewFieldSpecified;
	}
}
