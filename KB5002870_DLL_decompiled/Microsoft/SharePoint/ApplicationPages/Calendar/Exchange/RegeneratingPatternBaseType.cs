using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace Microsoft.SharePoint.ApplicationPages.Calendar.Exchange;

[DebuggerStepThrough]
[DesignerCategory("code")]
[GeneratedCode("svcutil", "3.0.4506.648")]
[Serializable]
[XmlInclude(typeof(DailyRegeneratingPatternType))]
[XmlInclude(typeof(MonthlyRegeneratingPatternType))]
[XmlInclude(typeof(WeeklyRegeneratingPatternType))]
[XmlInclude(typeof(YearlyRegeneratingPatternType))]
[XmlType(Namespace = "http://schemas.microsoft.com/exchange/services/2006/types")]
public abstract class RegeneratingPatternBaseType : IntervalRecurrencePatternBaseType
{
}
