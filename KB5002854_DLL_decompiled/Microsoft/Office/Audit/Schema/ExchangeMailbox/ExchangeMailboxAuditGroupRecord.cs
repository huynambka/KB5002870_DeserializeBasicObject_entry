using System;
using System.Collections.Generic;
using System.Runtime.Serialization;

namespace Microsoft.Office.Audit.Schema.ExchangeMailbox;

[DataContract]
public class ExchangeMailboxAuditGroupRecord : ExchangeMailboxAuditBaseRecord
{
	[DataMember(EmitDefaultValue = false)]
	public ExchangeFolder Folder { get; set; }

	[DataMember(EmitDefaultValue = false)]
	public bool? CrossMailboxOperation { get; set; }

	[DataMember(EmitDefaultValue = false)]
	public Guid? DestMailboxId { get; set; }

	[DataMember(EmitDefaultValue = false)]
	public string DestMailboxOwnerUPN { get; set; }

	[DataMember(EmitDefaultValue = false)]
	public string DestMailboxOwnerSid { get; set; }

	[DataMember(EmitDefaultValue = false)]
	public string DestMailboxOwnerMasterAccountSid { get; set; }

	[DataMember(EmitDefaultValue = false)]
	public ExchangeFolder DestFolder { get; set; }

	[DataMember(EmitDefaultValue = false)]
	public List<ExchangeFolder> Folders { get; set; }

	[DataMember(EmitDefaultValue = false)]
	public List<ExchangeItem> AffectedItems { get; set; }

	public ExchangeMailboxAuditGroupRecord()
	{
		base.RecordType = AuditLogRecordType.ExchangeItemGroup;
	}

	public override void Initialize()
	{
		base.Initialize();
		if (Folder != null)
		{
			Folder.Initialize();
		}
		if (DestFolder != null)
		{
			DestFolder.Initialize();
		}
		if (Folders != null)
		{
			foreach (ExchangeFolder folder in Folders)
			{
				folder.Initialize();
			}
		}
		if (AffectedItems == null)
		{
			return;
		}
		foreach (ExchangeItem affectedItem in AffectedItems)
		{
			affectedItem.Initialize();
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
