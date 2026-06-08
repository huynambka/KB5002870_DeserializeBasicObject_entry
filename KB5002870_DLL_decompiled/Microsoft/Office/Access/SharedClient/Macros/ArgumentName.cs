using System;

namespace Microsoft.Office.Access.SharedClient.Macros;

[NamedValues]
public enum ArgumentName
{
	[PreserveCase]
	Invalid,
	[PreserveCase]
	ControlName,
	[PreserveCase]
	Message,
	[PreserveCase]
	MacroName,
	[PreserveCase]
	OrderBy,
	[PreserveCase]
	Property,
	[PreserveCase]
	Record,
	[PreserveCase]
	Table,
	[PreserveCase]
	Value,
	[PreserveCase]
	Variable,
	[PreserveCase]
	View,
	[PreserveCase]
	Where
}
