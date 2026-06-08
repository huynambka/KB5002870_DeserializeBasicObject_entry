namespace Microsoft.Office.Access.Server.Macro.Runtime;

internal enum NextInstructionBehavior
{
	NextStatement,
	CancelRecordChange,
	ExitLoop,
	ExitMacro,
	ExitAllMacros
}
