using System.Runtime.InteropServices;
using System.Xml.Serialization;

namespace Microsoft.AnalysisServices;

[Guid("11DDA4D7-1862-4FA5-9246-46B20DB4BDC2")]
[XmlInclude(typeof(ProactiveCachingIncrementalProcessingBinding))]
[XmlInclude(typeof(ProactiveCachingObjectNotificationBinding))]
[XmlInclude(typeof(ProactiveCachingQueryBinding))]
public abstract class ProactiveCachingBinding : Binding
{
}
