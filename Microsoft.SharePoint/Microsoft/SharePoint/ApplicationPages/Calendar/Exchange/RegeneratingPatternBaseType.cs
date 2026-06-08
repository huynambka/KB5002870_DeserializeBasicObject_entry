using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace Microsoft.SharePoint.ApplicationPages.Calendar.Exchange
{
	// Token: 0x02000E07 RID: 3591
	[XmlInclude(typeof(DailyRegeneratingPatternType))]
	[DebuggerStepThrough]
	[DesignerCategory("code")]
	[XmlInclude(typeof(WeeklyRegeneratingPatternType))]
	[XmlType(Namespace = "http://schemas.microsoft.com/exchange/services/2006/types")]
	[XmlInclude(typeof(MonthlyRegeneratingPatternType))]
	[GeneratedCode("svcutil", "3.0.4506.648")]
	[XmlInclude(typeof(YearlyRegeneratingPatternType))]
	[Serializable]
	public abstract class RegeneratingPatternBaseType : IntervalRecurrencePatternBaseType
	{
	}
}
