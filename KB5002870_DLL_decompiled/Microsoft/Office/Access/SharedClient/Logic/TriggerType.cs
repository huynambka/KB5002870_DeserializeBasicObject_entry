using System;
using System.Runtime.Serialization;

namespace Microsoft.Office.Access.SharedClient.Logic;

[DataContract]
[Imported]
public enum TriggerType
{
	[EnumMember]
	ItemChanged,
	[EnumMember]
	ItemAdded,
	[EnumMember]
	StageApproved,
	[EnumMember]
	StageRejected,
	[EnumMember]
	StageResubmitted,
	[EnumMember]
	DataValidation
}
