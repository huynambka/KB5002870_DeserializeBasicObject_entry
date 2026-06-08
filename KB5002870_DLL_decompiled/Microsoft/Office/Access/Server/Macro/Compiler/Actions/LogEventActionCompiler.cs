using System;
using System.Collections.Generic;
using System.Workflow.ComponentModel;
using Microsoft.Office.Access.Server.Macro.Runtime;
using Microsoft.Office.Server.Diagnostics;

namespace Microsoft.Office.Access.Server.Macro.Compiler.Actions;

internal class LogEventActionCompiler : ActionCompilerBase
{
	public override string ActionName => "LogEvent";

	public override Dictionary<string, ActionArgument> TakenArguments
	{
		get
		{
			throw new NotImplementedException();
		}
	}

	public override Activity CompileAction(AxlMacroCompilationContext context, Dictionary<string, string> arguments)
	{
		LogEventActivity logEventActivity = AxlFragmentCompiler.CreateActionActivity<LogEventActivity>(context);
		logEventActivity.EventDescription = arguments["Description"];
		return logEventActivity;
	}

	public override void EnsureArgumentsAreValid(Dictionary<string, string> arguments)
	{
		if (!arguments.ContainsKey("Description"))
		{
			ULS.SendTraceTag(1681023607u, ULSCat.msoulscat_ACCSRV14_Data, ULSTraceLevel.Unexpected, "Description argument is required argument in LogEvent action.");
			throw new MacroCompilationException(AccessServerMessageId.MacroCompilationException_RequiredArgumentMissing, "Description", ActionName);
		}
		if (string.IsNullOrEmpty(arguments["Description"]))
		{
			ULS.SendTraceTag(1681023608u, ULSCat.msoulscat_ACCSRV14_Data, ULSTraceLevel.Unexpected, "Description argument must not be empty in LogEvent action.");
			throw new MacroCompilationException(AccessServerMessageId.MacroCompilationException_ArgumentValueNotSpecified, "Description", ActionName);
		}
	}
}
