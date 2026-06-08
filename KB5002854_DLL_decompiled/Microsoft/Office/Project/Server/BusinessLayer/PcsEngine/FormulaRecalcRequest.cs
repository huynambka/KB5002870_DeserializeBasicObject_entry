using System.Collections.Generic;
using System.Runtime.Serialization;

namespace Microsoft.Office.Project.Server.BusinessLayer.PcsEngine;

[DataContract]
public class FormulaRecalcRequest
{
	[DataMember]
	public ICollection<CustomFieldDescription> cfDescriptions { get; internal set; }

	[DataMember]
	public ICollection<LookupTableDescription> ltDescriptions { get; internal set; }

	[DataMember]
	public ICollection<TaskChildren> taskChildren { get; internal set; }

	[DataMember]
	public ChangesData dataForRecalc { get; internal set; }

	[DataMember]
	public ICollection<SingleDataChange> valuesToEvaluate { get; internal set; }

	[DataMember]
	public ICollection<TaskLeafDescendantsInfo> leafDescendantsData { get; internal set; }

	[DataMember]
	public ICollection<CalendarDescription> calDescriptions { get; internal set; }

	[DataMember]
	public ICollection<byte> defaultCalendar { get; internal set; }
}
