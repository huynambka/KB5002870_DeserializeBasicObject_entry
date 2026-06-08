using System.Runtime.Serialization;

namespace Microsoft.AnalysisServices.BackEnd;

[DataContract(Name = "KpiError")]
public class KpiError : SandboxError
{
	[DataMember(Name = "KpiErrorType", EmitDefaultValue = false)]
	private KpiErrorType type;

	public KpiErrorType Type => type;

	public KpiError(KpiErrorType errorType, string table, string measure, SandboxError measureError)
		: base(new Reference(ReferenceType.KPI, table, measure), measureError.Source, measureError.Location, measureError.Description, measureError.RowNumber)
	{
		type = errorType;
	}
}
