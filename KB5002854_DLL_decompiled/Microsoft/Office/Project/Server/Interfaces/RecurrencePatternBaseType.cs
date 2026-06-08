using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace Microsoft.Office.Project.Server.Interfaces;

[DebuggerStepThrough]
[DesignerCategory("code")]
[GeneratedCode("svcutil", "3.0.4506.2152")]
[Serializable]
[XmlInclude(typeof(AbsoluteMonthlyRecurrencePatternType))]
[XmlInclude(typeof(AbsoluteYearlyRecurrencePatternType))]
[XmlInclude(typeof(DailyRecurrencePatternType))]
[XmlInclude(typeof(DailyRegeneratingPatternType))]
[XmlInclude(typeof(IntervalRecurrencePatternBaseType))]
[XmlInclude(typeof(MonthlyRegeneratingPatternType))]
[XmlInclude(typeof(RegeneratingPatternBaseType))]
[XmlInclude(typeof(RelativeMonthlyRecurrencePatternType))]
[XmlInclude(typeof(RelativeYearlyRecurrencePatternType))]
[XmlInclude(typeof(WeeklyRecurrencePatternType))]
[XmlInclude(typeof(WeeklyRegeneratingPatternType))]
[XmlInclude(typeof(YearlyRegeneratingPatternType))]
[XmlType(Namespace = "http://schemas.microsoft.com/exchange/services/2006/types")]
public abstract class RecurrencePatternBaseType
{
}
