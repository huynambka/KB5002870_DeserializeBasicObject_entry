using System;

namespace Microsoft.Office.Access.Services.Expressions;

[Flags]
internal enum ExpressionContexts
{
	None = 0,
	Sql = 1,
	DataMacro = 2,
	CalculatedColumn = 4,
	JavaScript = 8,
	Filter = 0x10,
	ValidationAndDefaultValues = 0x20,
	DataTier = 0x27,
	All = 0x3F,
	NoCalculatedColumn = 0x3B
}
