using System.CodeDom;
using System.Collections.Generic;
using System.Globalization;
using Microsoft.Office.Access.Server.Macro;
using Microsoft.Office.Server.Diagnostics;

namespace Microsoft.Office.Access.Server.Quickflow.Compiler;

internal class RaiseErrorCompiler : ActionCompilerBase
{
	private const string ErrorNumberArgumentName = "Number";

	private const string DescriptionArgumentName = "Description";

	public override CodeStatement CompileAction(QuickflowCompilationContext context, Dictionary<string, string> arguments)
	{
		string item = null;
		if (arguments.ContainsKey("Description"))
		{
			item = arguments["Description"];
		}
		return ActionCompilerBase.CompileActionMethodCall("RaiseError", new List<object>(2)
		{
			arguments["Number"].Trim(),
			item
		});
	}

	public override void EnsureArgumentsAreValid(Dictionary<string, string> arguments)
	{
		if (arguments.Count > 2)
		{
			ULS.SendTraceTag(1630877289u, ULSCat.msoulscat_ACCSRV14_Data, ULSTraceLevel.Unexpected, "More than two arguments were passed to RaiseError.");
			throw new MacroCompilationException(AccessServerMessageId.MacroCompilationException_InvalidActionArgumentCount, "RaiseError", arguments.Count);
		}
		if (!arguments.ContainsKey("Number"))
		{
			ULS.SendTraceTag(1630877288u, ULSCat.msoulscat_ACCSRV14_Data, ULSTraceLevel.Unexpected, "ErrorNumber argument is required in RaiseError argument.");
			throw new MacroCompilationException(AccessServerMessageId.MacroCompilationException_InvalidActionArgument, "Number", "RaiseError");
		}
		string text = arguments["Number"].Trim();
		if (!int.TryParse(text, NumberStyles.Integer, CultureInfo.InvariantCulture, out var _) && text.Length > 0 && text[0] != '=')
		{
			ULS.SendTraceTag(1630877287u, ULSCat.msoulscat_ACCSRV14_Data, ULSTraceLevel.Unexpected, "ErrorNumber argument must be an integer or an expression.");
			throw new MacroCompilationException(AccessServerMessageId.MacroCompilationException_InvalidActionArgument, "Number", "RaiseError");
		}
	}
}
