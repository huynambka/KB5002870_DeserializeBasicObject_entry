using System;
using System.Collections.Generic;
using System.Runtime.Serialization;

namespace Microsoft.Office.Audit.Schema.AeD;

[DataContract]
public class AeDAuditRecord : AuditRecord
{
	[DataMember(EmitDefaultValue = false)]
	public DateTime? StartTime { get; set; }

	[DataMember(EmitDefaultValue = false)]
	public DateTime? EndTime { get; set; }

	[DataMember(EmitDefaultValue = false)]
	public Guid? CaseID { get; set; }

	[DataMember(EmitDefaultValue = false)]
	public string CaseName { get; set; }

	[DataMember(EmitDefaultValue = false)]
	public AeDObjectType AeDObjectType { get; set; }

	[DataMember(EmitDefaultValue = false)]
	public string ProcessBatchNumber { get; set; }

	[DataMember(EmitDefaultValue = false)]
	public bool? IsCalcNDOrET { get; set; }

	[DataMember(EmitDefaultValue = false)]
	public bool? IsCalcThemes { get; set; }

	[DataMember(EmitDefaultValue = false)]
	public string RevelanceIssue { get; set; }

	[DataMember(EmitDefaultValue = false)]
	public string AeDExportBatch { get; set; }

	[DataMember(EmitDefaultValue = false)]
	public List<NameValuePair> ExtendedProperties { get; set; }

	public override void Initialize()
	{
		base.Initialize();
	}

	public override void Validate()
	{
		base.Validate();
	}

	public override void Visit(IAuditRecordVisitor visitor)
	{
		visitor.Visit(this);
	}

	[OnDeserializing]
	private void OnDeserializing(StreamingContext context)
	{
		Initialize();
	}
}
