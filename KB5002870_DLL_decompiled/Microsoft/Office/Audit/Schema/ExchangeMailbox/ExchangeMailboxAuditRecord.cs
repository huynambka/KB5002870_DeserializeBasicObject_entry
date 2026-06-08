using System;
using System.Collections.Generic;
using System.Runtime.Serialization;

namespace Microsoft.Office.Audit.Schema.ExchangeMailbox;

[DataContract]
public class ExchangeMailboxAuditRecord : ExchangeMailboxAuditBaseRecord
{
	[DataMember(EmitDefaultValue = false)]
	public ExchangeItem Item { get; set; }

	[DataMember(EmitDefaultValue = false)]
	public List<string> ModifiedProperties { get; set; }

	[DataMember(EmitDefaultValue = false)]
	public LocalQueueADLookupInfo MbxLoginLocalQueueADLookupInfo { get; set; }

	[DataMember(EmitDefaultValue = false)]
	public string SendAsUserSmtp { get; set; }

	[DataMember(EmitDefaultValue = false)]
	public Guid? SendAsUserMailboxGuid { get; set; }

	[DataMember(EmitDefaultValue = false)]
	public string SendOnBehalfOfUserSmtp { get; set; }

	[DataMember(EmitDefaultValue = false)]
	public Guid? SendOnBehalfOfUserMailboxGuid { get; set; }

	public ExchangeMailboxAuditRecord()
	{
		base.RecordType = AuditLogRecordType.ExchangeItem;
	}

	public override void Initialize()
	{
		base.Initialize();
		if (Item != null)
		{
			Item.Initialize();
		}
		if (MbxLoginLocalQueueADLookupInfo != null)
		{
			MbxLoginLocalQueueADLookupInfo.Initialize();
		}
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
