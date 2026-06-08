namespace Microsoft.Office.Access.Server;

public enum FrontEndWebMethod
{
	Unknown,
	GetSubForm,
	UpdateRecords,
	DeleteRecords,
	InsertRecords,
	GetData,
	CloseSession,
	GetOptionList,
	UpdateOptionList,
	FixupRow,
	GetFormattedValue,
	GetAttachmentsList,
	RemoveAttachment,
	GetDistinctValues,
	RunDataMacro,
	GetDataMacroState,
	KeepAlive
}
