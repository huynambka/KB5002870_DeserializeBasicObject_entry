using System.CodeDom;
using System.Collections.Generic;
using Microsoft.Office.Access.Server.Macro;
using Microsoft.Office.Access.Server.Macro.Compiler;
using Microsoft.Office.Server.Diagnostics;

namespace Microsoft.Office.Access.Server.Quickflow.Compiler;

internal class SetFieldCompiler : ActionCompilerBase
{
	private const string FieldArgumentName = "Field";

	private const string ValueArgumentName = "Value";

	public override CodeStatement CompileAction(QuickflowCompilationContext context, Dictionary<string, string> arguments)
	{
		return ActionCompilerBase.CompileActionMethodCall("SetField", new List<object>(2)
		{
			arguments["Field"],
			arguments["Value"]
		});
	}

	public override void EnsureArgumentsAreValid(Dictionary<string, string> arguments)
	{
		if (!arguments.ContainsKey("Value"))
		{
			ULS.SendTraceTag(1667657269u, ULSCat.msoulscat_ACCSRV14_Data, ULSTraceLevel.Unexpected, "SetField action must have Field argument.");
			throw new MacroCompilationException(AccessServerMessageId.MacroCompilationException_ArgumentValueNotSpecified, "Value", "SetField");
		}
		if (!arguments.ContainsKey("Field"))
		{
			ULS.SendTraceTag(1681023795u, ULSCat.msoulscat_ACCSRV14_Data, ULSTraceLevel.Unexpected, "SetField action must have Field and Value argument.");
			throw new MacroCompilationException(AccessServerMessageId.MacroCompilationException_ArgumentValueNotSpecified, "Field", "SetField");
		}
		string text = arguments["Field"];
		try
		{
			ActionFragmentCompiler.ValidateFieldOrVariableName(text, allowProperties: true);
		}
		catch
		{
			ULS.SendTraceTag(1667657270u, ULSCat.msoulscat_ACCSRV14_Data, ULSTraceLevel.Unexpected, "Could not validate variable name '{0}'", text);
			throw new MacroCompilationException(AccessServerMessageId.MacroCompilationException_InvalidActionArgument, "Field", "SetField");
		}
		if (arguments.Count > 2)
		{
			ULS.SendTraceTag(1667657271u, ULSCat.msoulscat_ACCSRV14_Data, ULSTraceLevel.Unexpected, "Field and Value arguments are present in SetField action, but no other arguments are allowed.");
			throw new MacroCompilationException(AccessServerMessageId.MacroCompilationException_InvalidActionArgumentCount, "SetField", arguments.Count);
		}
	}
}
