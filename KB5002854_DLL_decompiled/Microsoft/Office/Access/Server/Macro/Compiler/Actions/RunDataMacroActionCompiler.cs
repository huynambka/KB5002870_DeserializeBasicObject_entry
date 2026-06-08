using System.Collections.Generic;
using System.Workflow.ComponentModel;
using Microsoft.Office.Access.Server.Macro.Runtime;

namespace Microsoft.Office.Access.Server.Macro.Compiler.Actions;

internal class RunDataMacroActionCompiler : ActionCompilerBase
{
	private static Dictionary<string, ActionArgument> s_takenArguments = new Dictionary<string, ActionArgument> { 
	{
		"MacroName",
		new ActionArgument("MacroName", isRequired: true)
	} };

	public override Dictionary<string, ActionArgument> TakenArguments => s_takenArguments;

	public override string ActionName => "RunDataMacro";

	public override Activity CompileAction(AxlMacroCompilationContext context, Dictionary<string, string> arguments)
	{
		return CompileAction(context, arguments, null);
	}

	public override Activity CompileAction(AxlMacroCompilationContext context, Dictionary<string, string> arguments, string parameters)
	{
		StringUtilities.ParseObjectAndProperty(arguments["MacroName"], out var objectName, out var propertyName);
		if (string.IsNullOrEmpty(objectName))
		{
			objectName = context.DataMacro.EntityName;
		}
		ReferencedMacroSequenceActivity referencedMacroSequenceActivity = AxlFragmentCompiler.CreateSequenceActivity<ReferencedMacroSequenceActivity>(context);
		referencedMacroSequenceActivity.ReferencedMacroFullName = arguments["MacroName"];
		referencedMacroSequenceActivity.ReferencedTableName = objectName;
		referencedMacroSequenceActivity.ReferencedMacroName = propertyName;
		referencedMacroSequenceActivity.ParameterValues = parameters;
		DataMacro dataMacro = MacroCompilationUtility.GetDataMacro(context.DataMacro.MSysAso, objectName, propertyName);
		ContextAwareSequenceActivity contextAwareSequenceActivity = dataMacro.CompileMacroActionsAgainstContext(context, parameters);
		referencedMacroSequenceActivity.Activities.AddRange(contextAwareSequenceActivity.Activities);
		return referencedMacroSequenceActivity;
	}
}
