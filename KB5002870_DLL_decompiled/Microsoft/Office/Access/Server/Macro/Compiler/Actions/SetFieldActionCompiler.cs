using System.Collections.Generic;
using System.Workflow.ComponentModel;
using Microsoft.Office.Access.Server.Macro.Runtime;
using Microsoft.Office.Server.Diagnostics;

namespace Microsoft.Office.Access.Server.Macro.Compiler.Actions;

internal class SetFieldActionCompiler : ActionCompilerBase
{
	private const string FieldActionArgumentName = "Field";

	private const string ValueActionArgumentName = "Value";

	private static Dictionary<string, ActionArgument> s_takenArguments = new Dictionary<string, ActionArgument>
	{
		{
			"Field",
			new ActionArgument("Field", isRequired: true)
		},
		{
			"Value",
			new ActionArgument("Value", isRequired: true)
		}
	};

	public override Dictionary<string, ActionArgument> TakenArguments => s_takenArguments;

	public override string ActionName => "SetField";

	public override void EnsureArgumentsAreValid(Dictionary<string, string> givenArguments)
	{
		base.EnsureArgumentsAreValid(givenArguments);
		string text = givenArguments["Field"];
		try
		{
			ActionFragmentCompiler.ValidateFieldOrVariableName(text, allowProperties: true);
		}
		catch
		{
			ULS.SendTraceTag(1700948281u, ULSCat.msoulscat_ACCSRV14_Data, ULSTraceLevel.Unexpected, "Could not validate variable name '{0}'", text);
			throw new MacroCompilationException(AccessServerMessageId.MacroCompilationException_InvalidActionArgument, "Field", ActionName);
		}
	}

	public override Activity CompileAction(AxlMacroCompilationContext context, Dictionary<string, string> arguments)
	{
		string fieldName = arguments["Field"];
		string value = arguments["Value"];
		SetFieldValueActivity setFieldValueActivity = AxlFragmentCompiler.CreateActionActivity<SetFieldValueActivity>(context);
		setFieldValueActivity.FieldName = fieldName;
		setFieldValueActivity.Value = value;
		return setFieldValueActivity;
	}
}
