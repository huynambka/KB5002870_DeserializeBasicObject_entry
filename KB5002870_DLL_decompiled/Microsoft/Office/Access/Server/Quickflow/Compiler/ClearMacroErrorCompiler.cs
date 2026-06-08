using System.CodeDom;
using System.Collections.Generic;
using Microsoft.Office.Access.Server.Macro;
using Microsoft.Office.Server.Diagnostics;

namespace Microsoft.Office.Access.Server.Quickflow.Compiler;

internal class ClearMacroErrorCompiler : ActionCompilerBase
{
	public override CodeStatement CompileAction(QuickflowCompilationContext context, Dictionary<string, string> arguments)
	{
		return ActionCompilerBase.CompileActionMethodCall("ClearMacroError", null);
	}

	public override void EnsureArgumentsAreValid(Dictionary<string, string> arguments)
	{
		if (arguments.Count > 0)
		{
			ULS.SendTraceTag(1664250681u, ULSCat.msoulscat_ACCSRV14_Data, ULSTraceLevel.Unexpected, "ClearMacroError does not take any arguments.");
			throw new MacroCompilationException(AccessServerMessageId.MacroCompilationException_InvalidActionArgumentCount, "ClearMacroError", arguments.Count);
		}
	}
}
