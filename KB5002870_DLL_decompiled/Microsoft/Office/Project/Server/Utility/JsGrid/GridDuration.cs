using System.Runtime.Serialization;
using Microsoft.Office.Project.Conversion;

namespace Microsoft.Office.Project.Server.Utility.JsGrid;

[DataContract]
internal class GridDuration : IDuration
{
	[DataMember]
	public int Value { get; set; }

	[DataMember]
	public DurationFormatType Format { get; set; }
}
