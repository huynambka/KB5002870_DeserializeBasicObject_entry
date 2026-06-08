using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace Microsoft.SharePoint.ApplicationPages.Calendar.Exchange
{
	// Token: 0x02000E91 RID: 3729
	[DesignerCategory("code")]
	[GeneratedCode("svcutil", "3.0.4506.648")]
	[DebuggerStepThrough]
	[XmlType(Namespace = "http://schemas.microsoft.com/exchange/services/2006/types")]
	[Serializable]
	public class WorkingHours
	{
		// Token: 0x17002FCD RID: 12237
		// (get) Token: 0x06009CB0 RID: 40112 RVA: 0x0040B90B File Offset: 0x00409B0B
		// (set) Token: 0x06009CB1 RID: 40113 RVA: 0x0040B913 File Offset: 0x00409B13
		[XmlElement(Order = 0)]
		public SerializableTimeZone TimeZone
		{
			get
			{
				return this.timeZoneField;
			}
			set
			{
				this.timeZoneField = value;
			}
		}

		// Token: 0x17002FCE RID: 12238
		// (get) Token: 0x06009CB2 RID: 40114 RVA: 0x0040B91C File Offset: 0x00409B1C
		// (set) Token: 0x06009CB3 RID: 40115 RVA: 0x0040B924 File Offset: 0x00409B24
		[XmlArray(Order = 1)]
		[XmlArrayItem(IsNullable = false)]
		public WorkingPeriod[] WorkingPeriodArray
		{
			get
			{
				return this.workingPeriodArrayField;
			}
			set
			{
				this.workingPeriodArrayField = value;
			}
		}

		// Token: 0x04005994 RID: 22932
		private SerializableTimeZone timeZoneField;

		// Token: 0x04005995 RID: 22933
		private WorkingPeriod[] workingPeriodArrayField;
	}
}
