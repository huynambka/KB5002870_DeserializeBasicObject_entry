using System;
using System.Collections.Generic;
using System.Runtime.Serialization;

namespace Microsoft.Office.CompliancePolicy.Dar;

[DataContract]
public class ComplianceTaskData
{
	[DataMember(EmitDefaultValue = false)]
	public int Completed { get; set; }

	[DataMember(EmitDefaultValue = false)]
	public int Yielded { get; set; }

	[DataMember(EmitDefaultValue = false)]
	public int TransientFailed { get; set; }

	[DataMember(EmitDefaultValue = false)]
	public int Failed { get; set; }

	[DataMember(EmitDefaultValue = false)]
	public string Scope { get; set; }

	[DataMember(EmitDefaultValue = false)]
	public string PermanentErrorMessage { get; set; }

	[DataMember(EmitDefaultValue = false)]
	public DateTime WhenPermanentErrorOccurredUTC { get; set; }

	[DataMember(EmitDefaultValue = false)]
	public IDictionary<string, string> DiagnosticsInfo { get; set; }

	[DataMember(EmitDefaultValue = false)]
	public IList<Guid> PoliciesScope { get; set; }
}
