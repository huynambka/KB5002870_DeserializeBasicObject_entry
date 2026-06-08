using System;
using System.Collections.Generic;
using System.Runtime.Serialization;

namespace Microsoft.Office.Audit.Schema.SharePoint;

[DataContract]
public class ProjectAuditRecord : SharePointBaseAuditRecord
{
	[DataMember(EmitDefaultValue = false)]
	public string Entity { get; set; }

	[DataMember(EmitDefaultValue = false)]
	public string Action { get; set; }

	[DataMember(EmitDefaultValue = false)]
	public Guid? OnBehalfOfResId { get; set; }

	[DataMember(EmitDefaultValue = false)]
	public List<NameValuePair> ExtendedProperties { get; set; }

	public ProjectAuditRecord()
	{
		base.RecordType = AuditLogRecordType.Project;
		base.Workload = WorkloadType.Project.ToString();
	}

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
