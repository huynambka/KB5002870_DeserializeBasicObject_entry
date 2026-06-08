using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace Microsoft.SharePoint.ApplicationPages.Calendar.Exchange
{
	// Token: 0x02000EBE RID: 3774
	[DesignerCategory("code")]
	[GeneratedCode("svcutil", "3.0.4506.648")]
	[XmlType(Namespace = "http://schemas.microsoft.com/exchange/services/2006/types")]
	[DebuggerStepThrough]
	[Serializable]
	public class MailboxData
	{
		// Token: 0x1700300B RID: 12299
		// (get) Token: 0x06009D57 RID: 40279 RVA: 0x0040BE81 File Offset: 0x0040A081
		// (set) Token: 0x06009D58 RID: 40280 RVA: 0x0040BE89 File Offset: 0x0040A089
		[XmlElement(Order = 0)]
		public EmailAddress Email
		{
			get
			{
				return this.emailField;
			}
			set
			{
				this.emailField = value;
			}
		}

		// Token: 0x1700300C RID: 12300
		// (get) Token: 0x06009D59 RID: 40281 RVA: 0x0040BE92 File Offset: 0x0040A092
		// (set) Token: 0x06009D5A RID: 40282 RVA: 0x0040BE9A File Offset: 0x0040A09A
		[XmlElement(Order = 1)]
		public MeetingAttendeeType AttendeeType
		{
			get
			{
				return this.attendeeTypeField;
			}
			set
			{
				this.attendeeTypeField = value;
			}
		}

		// Token: 0x1700300D RID: 12301
		// (get) Token: 0x06009D5B RID: 40283 RVA: 0x0040BEA3 File Offset: 0x0040A0A3
		// (set) Token: 0x06009D5C RID: 40284 RVA: 0x0040BEAB File Offset: 0x0040A0AB
		[XmlElement(Order = 2)]
		public bool ExcludeConflicts
		{
			get
			{
				return this.excludeConflictsField;
			}
			set
			{
				this.excludeConflictsField = value;
			}
		}

		// Token: 0x1700300E RID: 12302
		// (get) Token: 0x06009D5D RID: 40285 RVA: 0x0040BEB4 File Offset: 0x0040A0B4
		// (set) Token: 0x06009D5E RID: 40286 RVA: 0x0040BEBC File Offset: 0x0040A0BC
		[XmlIgnore]
		public bool ExcludeConflictsSpecified
		{
			get
			{
				return this.excludeConflictsFieldSpecified;
			}
			set
			{
				this.excludeConflictsFieldSpecified = value;
			}
		}

		// Token: 0x040059F6 RID: 23030
		private EmailAddress emailField;

		// Token: 0x040059F7 RID: 23031
		private MeetingAttendeeType attendeeTypeField;

		// Token: 0x040059F8 RID: 23032
		private bool excludeConflictsField;

		// Token: 0x040059F9 RID: 23033
		private bool excludeConflictsFieldSpecified;
	}
}
