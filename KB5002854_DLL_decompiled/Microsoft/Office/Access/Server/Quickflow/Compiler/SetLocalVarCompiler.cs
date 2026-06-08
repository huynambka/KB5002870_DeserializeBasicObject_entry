using System.CodeDom;
using System.Collections.Generic;
using Microsoft.Office.Access.Server.Macro;
using Microsoft.Office.Access.Server.Macro.Compiler;
using Microsoft.Office.Server.Diagnostics;

namespace Microsoft.Office.Access.Server.Quickflow.Compiler;

internal class SetLocalVarCompiler : ActionCompilerBase
{
	private const string NameArgumentName = "Name";

	private const string ValueArgumentName = "Value";

	public override CodeStatement CompileAction(QuickflowCompilationContext context, Dictionary<string, string> arguments)
	{
		return ActionCompilerBase.CompileActionMethodCall("SetLocalVar", new List<object>(2)
		{
			arguments["Name"],
			arguments["Value"]
		});
	}

	public override void EnsureArgumentsAreValid(Dictionary<string, string> arguments)
	{
		if (!arguments.ContainsKey("Value"))
		{
			ULS.SendTraceTag(1647404663u, ULSCat.msoulscat_ACCSRV14_Data, ULSTraceLevel.Unexpected, "SetLocalVar action must have Value argument.");
			throw new MacroCompilationException(AccessServerMessageId.MacroCompilationException_InvalidActionArgument, "Value", "SetLocalVar");
		}
		if (!arguments.ContainsKey("Name"))
		{
			ULS.SendTraceTag(1681023796u, ULSCat.msoulscat_ACCSRV14_Data, ULSTraceLevel.Unexpected, "SetLocalVar action must have Name argument.");
			throw new MacroCompilationException(AccessServerMessageId.MacroCompilationException_InvalidActionArgument, "Name", "SetLocalVar");
		}
		string text = arguments["Name"];
		try
		{
			ActionFragmentCompiler.ValidateFieldOrVariableName(text, allowProperties: false);
		}
		catch
		{
			ULS.SendTraceTag(1647404664u, ULSCat.msoulscat_ACCSRV14_Data, ULSTraceLevel.Unexpected, "Could not validate variable name '{0}'", text);
			throw new MacroCompilationException(AccessServerMessageId.MacroCompilationException_InvalidActionArgument, "Name", "SetLocalVar");
		}
		if (arguments.Count > 2)
		{
			ULS.SendTraceTag(1647404665u, ULSCat.msoulscat_ACCSRV14_Data, ULSTraceLevel.Unexpected, "Name and Value arguments are present in SetLocalVar action, but no other arguments are allowed.");
			throw new MacroCompilationException(AccessServerMessageId.MacroCompilationException_InvalidActionArgumentCount, "SetLocalVar", arguments.Count);
		}
	}
}
