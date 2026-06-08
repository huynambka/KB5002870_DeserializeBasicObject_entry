using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace Microsoft.SharePoint.ApplicationPages.Calendar.Exchange
{
	// Token: 0x02000E90 RID: 3728
	[DesignerCategory("code")]
	[DebuggerStepThrough]
	[XmlType(Namespace = "http://schemas.microsoft.com/exchange/services/2006/types")]
	[GeneratedCode("svcutil", "3.0.4506.648")]
	[Serializable]
	public class WorkingPeriod
	{
		// Token: 0x17002FCA RID: 12234
		// (get) Token: 0x06009CA9 RID: 40105 RVA: 0x0040B8D0 File Offset: 0x00409AD0
		// (set) Token: 0x06009CAA RID: 40106 RVA: 0x0040B8D8 File Offset: 0x00409AD8
		[XmlElement(Order = 0)]
		public string DayOfWeek
		{
			get
			{
				return this.dayOfWeekField;
			}
			set
			{
				this.dayOfWeekField = value;
			}
		}

		// Token: 0x17002FCB RID: 12235
		// (get) Token: 0x06009CAB RID: 40107 RVA: 0x0040B8E1 File Offset: 0x00409AE1
		// (set) Token: 0x06009CAC RID: 40108 RVA: 0x0040B8E9 File Offset: 0x00409AE9
		[XmlElement(Order = 1)]
		public int StartTimeInMinutes
		{
			get
			{
				return this.startTimeInMinutesField;
			}
			set
			{
				this.startTimeInMinutesField = value;
			}
		}

		// Token: 0x17002FCC RID: 12236
		// (get) Token: 0x06009CAD RID: 40109 RVA: 0x0040B8F2 File Offset: 0x00409AF2
		// (set) Token: 0x06009CAE RID: 40110 RVA: 0x0040B8FA File Offset: 0x00409AFA
		[XmlElement(Order = 2)]
		public int EndTimeInMinutes
		{
			get
			{
				return this.endTimeInMinutesField;
			}
			set
			{
				this.endTimeInMinutesField = value;
			}
		}

		// Token: 0x04005991 RID: 22929
		private string dayOfWeekField;

		// Token: 0x04005992 RID: 22930
		private int startTimeInMinutesField;

		// Token: 0x04005993 RID: 22931
		private int endTimeInMinutesField;
	}
}
