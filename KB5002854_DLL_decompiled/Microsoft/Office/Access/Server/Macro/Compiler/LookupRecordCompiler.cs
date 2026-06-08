using System.Workflow.ComponentModel;
using System.Xml;
using Microsoft.Office.Access.Server.Macro.Runtime;
using Microsoft.Office.Server.Diagnostics;

namespace Microsoft.Office.Access.Server.Macro.Compiler;

internal class LookupRecordCompiler : AxlFragmentCompiler
{
	public override Activity CompileXmlChunk(AxlMacroCompilationContext context, XmlReader axlReader)
	{
		if (axlReader.Name != "LookUpRecord")
		{
			ULS.SendTraceTag(926251320u, ULSCat.msoulscat_ACCSRV14_Data, ULSTraceLevel.Unexpected, "LookupRecord clause is expected.");
			throw new MacroCompilationException(AccessServerMessageId.MacroCompilationException_InvalidAxl);
		}
		QueryDataCompilationHelper queryDataCompilationHelper = new QueryDataCompilationHelper();
		queryDataCompilationHelper.ParseDataSection(axlReader);
		string name = axlReader.Name;
		AxlFragmentCompiler fragmentCompiler = AxlFragmentCompiler.GetFragmentCompiler(name);
		LookupRecordActivity lookupRecordActivity = AxlFragmentCompiler.CreateSequenceActivity<LookupRecordActivity>(context);
		lookupRecordActivity.Alias = queryDataCompilationHelper.Alias;
		lookupRecordActivity.Query = queryDataCompilationHelper.Query;
		lookupRecordActivity.ListName = queryDataCompilationHelper.ListName;
		lookupRecordActivity.Parameters = queryDataCompilationHelper.Parameters;
		lookupRecordActivity.WhereCondition = queryDataCompilationHelper.WhereCondition;
		Activity item = fragmentCompiler.CompileXmlChunk(context, axlReader);
		axlReader.ReadEndElement();
		lookupRecordActivity.Activities.Add(item);
		return lookupRecordActivity;
	}
}
