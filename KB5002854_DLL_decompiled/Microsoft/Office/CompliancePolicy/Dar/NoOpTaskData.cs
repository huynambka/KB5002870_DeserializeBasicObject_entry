using System;
using System.Collections.Generic;
using System.Runtime.Serialization;

namespace Microsoft.Office.CompliancePolicy.Dar;

[DataContract]
public class NoOpTaskData
{
	[DataMember(EmitDefaultValue = false)]
	public List<DarTaskExecutionResult> States { get; set; }

	[DataMember(EmitDefaultValue = false)]
	public List<DarTaskState> StateHistory { get; set; }

	[DataMember(EmitDefaultValue = false)]
	public TimeSpan SimulatedDelay { get; set; }
}
