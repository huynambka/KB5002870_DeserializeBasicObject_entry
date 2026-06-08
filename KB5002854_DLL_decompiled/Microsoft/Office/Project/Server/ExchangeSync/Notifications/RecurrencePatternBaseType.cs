using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace Microsoft.Office.Project.Server.ExchangeSync.Notifications;

[DebuggerStepThrough]
[DesignerCategory("code")]
[GeneratedCode("wsdl", "2.0.50727.42")]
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
