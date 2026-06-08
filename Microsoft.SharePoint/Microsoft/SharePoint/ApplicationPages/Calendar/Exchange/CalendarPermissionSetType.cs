using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace Microsoft.SharePoint.ApplicationPages.Calendar.Exchange
{
	// Token: 0x02000E3E RID: 3646
	[DebuggerStepThrough]
	[GeneratedCode("svcutil", "3.0.4506.648")]
	[XmlType(Namespace = "http://schemas.microsoft.com/exchange/services/2006/types")]
	[DesignerCategory("code")]
	[Serializable]
	public class CalendarPermissionSetType
	{
		// Token: 0x17002F13 RID: 12051
		// (get) Token: 0x06009AF6 RID: 39670 RVA: 0x0040AA81 File Offset: 0x00408C81
		// (set) Token: 0x06009AF7 RID: 39671 RVA: 0x0040AA89 File Offset: 0x00408C89
		[XmlArray(Order = 0)]
		[XmlArrayItem("CalendarPermission", IsNullable = false)]
		public CalendarPermissionType[] CalendarPermissions
		{
			get
			{
				return this.calendarPermissionsField;
			}
			set
			{
				this.calendarPermissionsField = value;
			}
		}

		// Token: 0x17002F14 RID: 12052
		// (get) Token: 0x06009AF8 RID: 39672 RVA: 0x0040AA92 File Offset: 0x00408C92
		// (set) Token: 0x06009AF9 RID: 39673 RVA: 0x0040AA9A File Offset: 0x00408C9A
		[XmlArray(Order = 1)]
		[XmlArrayItem("UnknownEntry", IsNullable = false)]
		public string[] UnknownEntries
		{
			get
			{
				return this.unknownEntriesField;
			}
			set
			{
				this.unknownEntriesField = value;
			}
		}

		// Token: 0x0400588B RID: 22667
		private CalendarPermissionType[] calendarPermissionsField;

		// Token: 0x0400588C RID: 22668
		private string[] unknownEntriesField;
	}
}
