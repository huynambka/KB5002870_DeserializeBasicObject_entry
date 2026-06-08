using System.Workflow.ComponentModel;
using System.Xml;
using Microsoft.Office.Access.Server.Macro.Runtime;
using Microsoft.Office.Server.Diagnostics;

namespace Microsoft.Office.Access.Server.Macro.Compiler;

internal class ForEachRecordCompiler : AxlFragmentCompiler
{
	public override Activity CompileXmlChunk(AxlMacroCompilationContext context, XmlReader axlReader)
	{
		if (axlReader.Name != "ForEachRecord")
		{
			ULS.SendTraceTag(880441143u, ULSCat.msoulscat_ACCSRV14_Data, ULSTraceLevel.Unexpected, "ForEachRecord clause is expected.");
			throw new MacroCompilationException(AccessServerMessageId.MacroCompilationException_InvalidAxl);
		}
		QueryDataCompilationHelper queryDataCompilationHelper = new QueryDataCompilationHelper();
		queryDataCompilationHelper.ParseDataSection(axlReader);
		string name = axlReader.Name;
		AxlFragmentCompiler fragmentCompiler = AxlFragmentCompiler.GetFragmentCompiler(name);
		ForEachRecordActivity forEachRecordActivity = new ForEachRecordActivity();
		forEachRecordActivity.Name = context.GetNextActivityID();
		context.ForEachRecordCount++;
		forEachRecordActivity.Alias = queryDataCompilationHelper.Alias;
		forEachRecordActivity.SetBinding(ForEachRecordActivity.__ContextProperty, new ActivityBind(((Activity)(object)context.RootActivity).Name, "__context"));
		forEachRecordActivity.SetBinding(ForEachRecordActivity.__MacroExecutionContextProperty, new ActivityBind(((Activity)(object)context.RootActivity).Name, "__macroExecutionContext"));
		forEachRecordActivity.Query = queryDataCompilationHelper.Query;
		forEachRecordActivity.ListName = queryDataCompilationHelper.ListName;
		forEachRecordActivity.Parameters = queryDataCompilationHelper.Parameters;
		forEachRecordActivity.WhereCondition = queryDataCompilationHelper.WhereCondition;
		Activity item = fragmentCompiler.CompileXmlChunk(context, axlReader);
		axlReader.ReadEndElement();
		forEachRecordActivity.Activities.Add(item);
		context.ForEachRecordCount--;
		return forEachRecordActivity;
	}
}
