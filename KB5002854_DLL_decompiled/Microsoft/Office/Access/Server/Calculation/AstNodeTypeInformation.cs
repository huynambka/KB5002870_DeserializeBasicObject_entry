using System;

namespace Microsoft.Office.Access.Server.Calculation;

[Flags]
internal enum AstNodeTypeInformation
{
	Undefined = 0,
	Number = 1,
	String = 2,
	Boolean = 4,
	Error = 8,
	Date = 0x10,
	TypeMask = 0x1F,
	StaticFunction = 0x100,
	DynamicFunction = 0x200,
	UserFunction = 0x400,
	MultipleTypes = 0x8000
}
