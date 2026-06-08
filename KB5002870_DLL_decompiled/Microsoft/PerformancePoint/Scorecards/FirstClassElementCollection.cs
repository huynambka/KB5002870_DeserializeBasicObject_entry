using System;
using System.Xml.Serialization;
using Microsoft.PerformancePoint.Scorecards.Indicators;

namespace Microsoft.PerformancePoint.Scorecards;

[Serializable]
[XmlInclude(typeof(Dashboard))]
[XmlInclude(typeof(DataSource))]
[XmlInclude(typeof(Filter))]
[XmlInclude(typeof(Indicator))]
[XmlInclude(typeof(Kpi))]
[XmlInclude(typeof(ReportView))]
[XmlInclude(typeof(Scorecard))]
public class FirstClassElementCollection : FirstClassElementCollectionBase<FirstClassElementCollection, FirstClassElement>
{
}
