using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace Microsoft.SharePoint.ApplicationPages.Calendar.Exchange
{
	// Token: 0x02000E96 RID: 3734
	[DesignerCategory("code")]
	[XmlType(Namespace = "http://schemas.microsoft.com/exchange/services/2006/types")]
	[GeneratedCode("svcutil", "3.0.4506.648")]
	[DebuggerStepThrough]
	[Serializable]
	public class FreeBusyView
	{
		// Token: 0x17002FE4 RID: 12260
		// (get) Token: 0x06009CE3 RID: 40163 RVA: 0x0040BABA File Offset: 0x00409CBA
		// (set) Token: 0x06009CE4 RID: 40164 RVA: 0x0040BAC2 File Offset: 0x00409CC2
		[XmlElement(Order = 0)]
		public FreeBusyViewType FreeBusyViewType
		{
			get
			{
				return this.freeBusyViewTypeField;
			}
			set
			{
				this.freeBusyViewTypeField = value;
			}
		}

		// Token: 0x17002FE5 RID: 12261
		// (get) Token: 0x06009CE5 RID: 40165 RVA: 0x0040BACB File Offset: 0x00409CCB
		// (set) Token: 0x06009CE6 RID: 40166 RVA: 0x0040BAD3 File Offset: 0x00409CD3
		[XmlElement(Order = 1)]
		public string MergedFreeBusy
		{
			get
			{
				return this.mergedFreeBusyField;
			}
			set
			{
				this.mergedFreeBusyField = value;
			}
		}

		// Token: 0x17002FE6 RID: 12262
		// (get) Token: 0x06009CE7 RID: 40167 RVA: 0x0040BADC File Offset: 0x00409CDC
		// (set) Token: 0x06009CE8 RID: 40168 RVA: 0x0040BAE4 File Offset: 0x00409CE4
		[XmlArrayItem(IsNullable = false)]
		[XmlArray(Order = 2)]
		public CalendarEvent[] CalendarEventArray
		{
			get
			{
				return this.calendarEventArrayField;
			}
			set
			{
				this.calendarEventArrayField = value;
			}
		}

		// Token: 0x17002FE7 RID: 12263
		// (get) Token: 0x06009CE9 RID: 40169 RVA: 0x0040BAED File Offset: 0x00409CED
		// (set) Token: 0x06009CEA RID: 40170 RVA: 0x0040BAF5 File Offset: 0x00409CF5
		[XmlElement(Order = 3)]
		public WorkingHours WorkingHours
		{
			get
			{
				return this.workingHoursField;
			}
			set
			{
				this.workingHoursField = value;
			}
		}

		// Token: 0x040059AB RID: 22955
		private FreeBusyViewType freeBusyViewTypeField;

		// Token: 0x040059AC RID: 22956
		private string mergedFreeBusyField;

		// Token: 0x040059AD RID: 22957
		private CalendarEvent[] calendarEventArrayField;

		// Token: 0x040059AE RID: 22958
		private WorkingHours workingHoursField;
	}
}
