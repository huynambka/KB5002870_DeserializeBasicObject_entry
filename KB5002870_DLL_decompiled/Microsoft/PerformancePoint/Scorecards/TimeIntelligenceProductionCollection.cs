using System;
using System.Collections.ObjectModel;
using System.Runtime.Serialization;
using System.Xml.Serialization;

namespace Microsoft.PerformancePoint.Scorecards;

[KnownType(typeof(TimeIntelligenceMdxMemberProduction))]
[KnownType(typeof(TimeIntelligenceMdxSetProduction))]
[KnownType(typeof(TimeIntelligenceMemberProduction))]
[KnownType(typeof(TimeIntelligenceProduction))]
[KnownType(typeof(TimeIntelligenceSetProduction))]
[KnownType(typeof(TimeIntelligenceTabularMemberProduction))]
[KnownType(typeof(TimeIntelligenceTabularSetProduction))]
[Serializable]
[XmlInclude(typeof(TimeIntelligenceMdxMemberProduction))]
[XmlInclude(typeof(TimeIntelligenceMdxSetProduction))]
[XmlInclude(typeof(TimeIntelligenceMemberProduction))]
[XmlInclude(typeof(TimeIntelligenceProduction))]
[XmlInclude(typeof(TimeIntelligenceSetProduction))]
[XmlInclude(typeof(TimeIntelligenceTabularMemberProduction))]
[XmlInclude(typeof(TimeIntelligenceTabularSetProduction))]
public class TimeIntelligenceProductionCollection : Collection<TimeIntelligenceProduction>
{
}
