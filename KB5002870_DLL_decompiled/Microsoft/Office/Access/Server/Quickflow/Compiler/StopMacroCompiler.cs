using System.CodeDom;
using System.Collections.Generic;
using Microsoft.Office.Access.Server.Macro;
using Microsoft.Office.Server.Diagnostics;

namespace Microsoft.Office.Access.Server.Quickflow.Compiler;

internal class StopMacroCompiler : ActionCompilerBase
{
	public override CodeStatement CompileAction(QuickflowCompilationContext context, Dictionary<string, string> arguments)
	{
		return ActionCompilerBase.CompileActionMethodCall("StopMacro", null);
	}

	public override void EnsureArgumentsAreValid(Dictionary<string, string> arguments)
	{
		if (arguments != null && arguments.Count > 0)
		{
			ULS.SendTraceTag(1651061810u, ULSCat.msoulscat_ACCSRV14_Data, ULSTraceLevel.Unexpected, "StopMacro action does not take any arguments.");
			throw new MacroCompilationException(AccessServerMessageId.MacroCompilationException_InvalidActionArgumentCount, "StopMacro", arguments.Count);
		}
	}
}
