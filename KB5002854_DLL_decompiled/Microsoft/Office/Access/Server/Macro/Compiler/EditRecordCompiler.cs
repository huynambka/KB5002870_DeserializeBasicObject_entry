using System.Workflow.ComponentModel;
using System.Xml;
using Microsoft.Office.Access.Server.Macro.Runtime;
using Microsoft.Office.Server.Diagnostics;

namespace Microsoft.Office.Access.Server.Macro.Compiler;

internal class EditRecordCompiler : AxlFragmentCompiler
{
	public override Activity CompileXmlChunk(AxlMacroCompilationContext context, XmlReader axlReader)
	{
		if (axlReader.Name != "EditRecord")
		{
			ULS.SendTraceTag(1667657266u, ULSCat.msoulscat_ACCSRV14_Data, ULSTraceLevel.Unexpected, "EditRecord clause is expected. Actual: {0}", axlReader.Name);
			throw new MacroCompilationException(AccessServerMessageId.MacroCompilationException_InvalidAxl);
		}
		EditRecordActivity editRecordActivity = new EditRecordActivity();
		editRecordActivity.Name = context.GetNextActivityID();
		QueryDataCompilationHelper queryDataCompilationHelper = new QueryDataCompilationHelper();
		queryDataCompilationHelper.ParseDataSection(axlReader);
		editRecordActivity.SetBinding(EditRecordActivity.__ContextProperty, new ActivityBind(((Activity)(object)context.RootActivity).Name, "__context"));
		editRecordActivity.SetBinding(EditRecordActivity.__MacroExecutionContextProperty, new ActivityBind(((Activity)(object)context.RootActivity).Name, "__macroExecutionContext"));
		editRecordActivity.Alias = queryDataCompilationHelper.Alias;
		string name = axlReader.Name;
		AxlFragmentCompiler fragmentCompiler = AxlFragmentCompiler.GetFragmentCompiler(name);
		Activity item = fragmentCompiler.CompileXmlChunk(context, axlReader);
		axlReader.ReadEndElement();
		editRecordActivity.Activities.Add(item);
		return editRecordActivity;
	}
}
