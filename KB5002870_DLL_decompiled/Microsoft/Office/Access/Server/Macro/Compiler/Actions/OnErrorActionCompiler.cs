using System;
using System.Collections.Generic;
using System.Workflow.ComponentModel;
using Microsoft.Office.Access.Server.Macro.Runtime;
using Microsoft.Office.Server.Diagnostics;

namespace Microsoft.Office.Access.Server.Macro.Compiler.Actions;

internal class OnErrorActionCompiler : ActionCompilerBase
{
	public override Dictionary<string, ActionArgument> TakenArguments
	{
		get
		{
			throw new NotImplementedException();
		}
	}

	public override string ActionName => "OnError";

	public override Activity CompileAction(AxlMacroCompilationContext context, Dictionary<string, string> arguments)
	{
		OnErrorActivity onErrorActivity = AxlFragmentCompiler.CreateActionActivity<OnErrorActivity>(context);
		string text = arguments["GoTo"];
		if (text.Equals("Next", StringComparison.CurrentCultureIgnoreCase))
		{
			onErrorActivity.OnErrorBehavior = OnErrorBehavior.OnErrorGoNext.ToString();
		}
		else if (text.Equals("Fail", StringComparison.CurrentCultureIgnoreCase))
		{
			onErrorActivity.OnErrorBehavior = OnErrorBehavior.OnErrorFail.ToString();
		}
		return onErrorActivity;
	}

	public override void EnsureArgumentsAreValid(Dictionary<string, string> arguments)
	{
		if (arguments.Count != 1)
		{
			ULS.SendTraceTag(926446697u, ULSCat.msoulscat_ACCSRV14_Data, ULSTraceLevel.Unexpected, "1 argument is expected in OnError action");
			throw new MacroCompilationException(AccessServerMessageId.MacroCompilationException_InvalidActionArgument, string.Empty, ActionName);
		}
		if (!arguments.ContainsKey("GoTo"))
		{
			ULS.SendTraceTag(1681023793u, ULSCat.msoulscat_ACCSRV14_Data, ULSTraceLevel.Unexpected, "GoTo is required argument in this action");
			throw new MacroCompilationException(AccessServerMessageId.MacroCompilationException_RequiredArgumentMissing, "GoTo", ActionName);
		}
		string text = arguments["GoTo"];
		if (!text.Equals("Next", StringComparison.CurrentCultureIgnoreCase) && !text.Equals("Fail", StringComparison.CurrentCultureIgnoreCase))
		{
			ULS.SendTraceTag(926446698u, ULSCat.msoulscat_ACCSRV14_Data, ULSTraceLevel.Unexpected, "Goto argument must be either 0 (GoNext), 1 (GoTo) or 2 (Fail).");
			throw new MacroCompilationException(AccessServerMessageId.MacroCompilationException_InvalidActionArgument, "GoTo", ActionName);
		}
	}
}
