using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint;

[ClientCallableType(Name = "FieldType", ServerTypeId = "{5760D11E-6E91-4eb1-AEF5-272502AEDF52}")]
[SubsetCallableType]
public enum SPFieldType
{
	Invalid,
	Integer,
	Text,
	Note,
	DateTime,
	Counter,
	Choice,
	Lookup,
	Boolean,
	Number,
	Currency,
	URL,
	Computed,
	Threading,
	Guid,
	MultiChoice,
	GridChoice,
	Calculated,
	File,
	Attachments,
	User,
	Recurrence,
	CrossProjectLink,
	ModStat,
	Error,
	ContentTypeId,
	PageSeparator,
	ThreadIndex,
	WorkflowStatus,
	AllDayEvent,
	WorkflowEventType,
	Geolocation,
	OutcomeChoice,
	MaxItems
}
