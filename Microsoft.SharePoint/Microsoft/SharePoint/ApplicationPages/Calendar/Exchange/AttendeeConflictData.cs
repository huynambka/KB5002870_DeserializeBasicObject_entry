using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace Microsoft.SharePoint.ApplicationPages.Calendar.Exchange
{
	// Token: 0x02000E87 RID: 3719
	[XmlInclude(typeof(UnknownAttendeeConflictData))]
	[XmlInclude(typeof(TooBigGroupAttendeeConflictData))]
	[DesignerCategory("code")]
	[GeneratedCode("svcutil", "3.0.4506.648")]
	[DebuggerStepThrough]
	[XmlInclude(typeof(IndividualAttendeeConflictData))]
	[XmlInclude(typeof(GroupAttendeeConflictData))]
	[XmlType(Namespace = "http://schemas.microsoft.com/exchange/services/2006/types")]
	[Serializable]
	public abstract class AttendeeConflictData
	{
	}
}
