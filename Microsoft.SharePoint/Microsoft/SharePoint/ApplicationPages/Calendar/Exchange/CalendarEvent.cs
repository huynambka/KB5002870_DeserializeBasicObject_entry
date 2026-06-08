using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace Microsoft.SharePoint.ApplicationPages.Calendar.Exchange
{
	// Token: 0x02000E95 RID: 3733
	[XmlType(Namespace = "http://schemas.microsoft.com/exchange/services/2006/types")]
	[GeneratedCode("svcutil", "3.0.4506.648")]
	[DesignerCategory("code")]
	[DebuggerStepThrough]
	[Serializable]
	public class CalendarEvent
	{
		// Token: 0x17002FE0 RID: 12256
		// (get) Token: 0x06009CDA RID: 40154 RVA: 0x0040BA6E File Offset: 0x00409C6E
		// (set) Token: 0x06009CDB RID: 40155 RVA: 0x0040BA76 File Offset: 0x00409C76
		[XmlElement(Order = 0)]
		public DateTime StartTime
		{
			get
			{
				return this.startTimeField;
			}
			set
			{
				this.startTimeField = value;
			}
		}

		// Token: 0x17002FE1 RID: 12257
		// (get) Token: 0x06009CDC RID: 40156 RVA: 0x0040BA7F File Offset: 0x00409C7F
		// (set) Token: 0x06009CDD RID: 40157 RVA: 0x0040BA87 File Offset: 0x00409C87
		[XmlElement(Order = 1)]
		public DateTime EndTime
		{
			get
			{
				return this.endTimeField;
			}
			set
			{
				this.endTimeField = value;
			}
		}

		// Token: 0x17002FE2 RID: 12258
		// (get) Token: 0x06009CDE RID: 40158 RVA: 0x0040BA90 File Offset: 0x00409C90
		// (set) Token: 0x06009CDF RID: 40159 RVA: 0x0040BA98 File Offset: 0x00409C98
		[XmlElement(Order = 2)]
		public LegacyFreeBusyType BusyType
		{
			get
			{
				return this.busyTypeField;
			}
			set
			{
				this.busyTypeField = value;
			}
		}

		// Token: 0x17002FE3 RID: 12259
		// (get) Token: 0x06009CE0 RID: 40160 RVA: 0x0040BAA1 File Offset: 0x00409CA1
		// (set) Token: 0x06009CE1 RID: 40161 RVA: 0x0040BAA9 File Offset: 0x00409CA9
		[XmlElement(Order = 3)]
		public CalendarEventDetails CalendarEventDetails
		{
			get
			{
				return this.calendarEventDetailsField;
			}
			set
			{
				this.calendarEventDetailsField = value;
			}
		}

		// Token: 0x040059A7 RID: 22951
		private DateTime startTimeField;

		// Token: 0x040059A8 RID: 22952
		private DateTime endTimeField;

		// Token: 0x040059A9 RID: 22953
		private LegacyFreeBusyType busyTypeField;

		// Token: 0x040059AA RID: 22954
		private CalendarEventDetails calendarEventDetailsField;
	}
}
