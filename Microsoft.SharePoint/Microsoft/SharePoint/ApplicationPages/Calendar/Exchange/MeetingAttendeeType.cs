using System;
using System.CodeDom.Compiler;
using System.Xml.Serialization;

namespace Microsoft.SharePoint.ApplicationPages.Calendar.Exchange
{
	// Token: 0x02000EBF RID: 3775
	[GeneratedCode("svcutil", "3.0.4506.648")]
	[XmlType(Namespace = "http://schemas.microsoft.com/exchange/services/2006/types")]
	[Serializable]
	public enum MeetingAttendeeType
	{
		// Token: 0x040059FB RID: 23035
		Organizer,
		// Token: 0x040059FC RID: 23036
		Required,
		// Token: 0x040059FD RID: 23037
		Optional,
		// Token: 0x040059FE RID: 23038
		Room,
		// Token: 0x040059FF RID: 23039
		Resource
	}
}
