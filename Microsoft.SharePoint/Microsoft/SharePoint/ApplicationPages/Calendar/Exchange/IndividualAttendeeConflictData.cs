using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace Microsoft.SharePoint.ApplicationPages.Calendar.Exchange
{
	// Token: 0x02000E89 RID: 3721
	[GeneratedCode("svcutil", "3.0.4506.648")]
	[DebuggerStepThrough]
	[DesignerCategory("code")]
	[XmlType(Namespace = "http://schemas.microsoft.com/exchange/services/2006/types")]
	[Serializable]
	public class IndividualAttendeeConflictData : AttendeeConflictData
	{
		// Token: 0x17002FC0 RID: 12224
		// (get) Token: 0x06009C8F RID: 40079 RVA: 0x0040B7F6 File Offset: 0x004099F6
		// (set) Token: 0x06009C90 RID: 40080 RVA: 0x0040B7FE File Offset: 0x004099FE
		[XmlElement(Order = 0)]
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

		// Token: 0x04005982 RID: 22914
		private LegacyFreeBusyType busyTypeField;
	}
}
