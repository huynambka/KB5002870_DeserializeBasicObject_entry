using System;
using System.CodeDom;
using System.Collections.Generic;
using Microsoft.Office.Access.Server.Macro;
using Microsoft.Office.Access.Server.Macro.Runtime;
using Microsoft.Office.Server.Diagnostics;

namespace Microsoft.Office.Access.Server.Quickflow.Compiler;

internal class OnErrorCompiler : ActionCompilerBase
{
	public override CodeStatement CompileAction(QuickflowCompilationContext context, Dictionary<string, string> arguments)
	{
		OnErrorBehavior onErrorBehavior = OnErrorBehavior.OnErrorFail;
		if (arguments["GoTo"].Equals("Next", StringComparison.CurrentCultureIgnoreCase))
		{
			onErrorBehavior = OnErrorBehavior.OnErrorGoNext;
		}
		return ActionCompilerBase.CompileActionMethodCall("OnError", new List<object>(1) { onErrorBehavior });
	}

	public override void EnsureArgumentsAreValid(Dictionary<string, string> arguments)
	{
		if (!arguments.ContainsKey("GoTo"))
		{
			ULS.SendTraceTag(1651061626u, ULSCat.msoulscat_ACCSRV14_Data, ULSTraceLevel.Unexpected, "'GoTo' argument is required in RaiseError argument.");
			throw new MacroCompilationException(AccessServerMessageId.MacroCompilationException_InvalidActionArgument);
		}
		if (!arguments["GoTo"].Equals("Next", StringComparison.CurrentCultureIgnoreCase) && !arguments["GoTo"].Equals("Fail", StringComparison.CurrentCultureIgnoreCase))
		{
			ULS.SendTraceTag(1651061808u, ULSCat.msoulscat_ACCSRV14_Data, ULSTraceLevel.Unexpected, "'GoTo' argument must be either 'GoNext' or 'Fail' in Validate events.");
			throw new MacroCompilationException(AccessServerMessageId.MacroCompilationException_InvalidActionArgument, "GoTo", "OnError");
		}
		if (arguments.Count > 1)
		{
			ULS.SendTraceTag(1651061809u, ULSCat.msoulscat_ACCSRV14_Data, ULSTraceLevel.Unexpected, "'GoTo' argument is present in OnError action, but no other arguments are allowed.");
			throw new MacroCompilationException(AccessServerMessageId.MacroCompilationException_InvalidActionArgumentCount, "OnError", arguments.Count);
		}
	}
}
