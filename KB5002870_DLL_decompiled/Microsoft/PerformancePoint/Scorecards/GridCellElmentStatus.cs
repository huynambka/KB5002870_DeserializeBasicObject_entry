using System;
using System.Xml.Serialization;

namespace Microsoft.PerformancePoint.Scorecards;

[Serializable]
public enum GridCellElmentStatus
{
	[XmlEnum("0")]
	OK,
	[XmlEnum("1")]
	InError,
	[XmlEnum("2")]
	IsNull
}
