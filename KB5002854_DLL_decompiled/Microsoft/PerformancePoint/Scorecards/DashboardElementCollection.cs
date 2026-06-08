using System;
using System.Runtime.Serialization;
using System.Xml.Serialization;

namespace Microsoft.PerformancePoint.Scorecards;

[KnownType(typeof(DashboardElementContainer))]
[KnownType(typeof(DashboardItem))]
[Serializable]
[XmlInclude(typeof(DashboardElementContainer))]
[XmlInclude(typeof(DashboardItem))]
public class DashboardElementCollection : ElementCollectionBase<DashboardElementCollection, DashboardElement>
{
}
