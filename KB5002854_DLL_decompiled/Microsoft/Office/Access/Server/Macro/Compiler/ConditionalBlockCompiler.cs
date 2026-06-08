using System;
using System.Workflow.Activities;
using System.Workflow.ComponentModel;
using System.Xml;
using Microsoft.Office.Server.Diagnostics;

namespace Microsoft.Office.Access.Server.Macro.Compiler;

internal class ConditionalBlockCompiler : AxlFragmentCompiler
{
	public override Activity CompileXmlChunk(AxlMacroCompilationContext context, XmlReader axlReader)
	{
		IfElseActivity ifElseActivity = new IfElseActivity();
		ifElseActivity.Name = context.GetNextActivityID();
		if (!string.Equals(axlReader.Name, "ConditionalBlock", StringComparison.OrdinalIgnoreCase))
		{
			ULS.SendTraceTag(880441139u, ULSCat.msoulscat_ACCSRV14_Data, ULSTraceLevel.Unexpected, "<ConditionalBlock /> clause is expected to be passed into this compiler");
			throw new MacroCompilationException(AccessServerMessageId.MacroCompilationException_InvalidAxl);
		}
		XmlReader xmlReader = null;
		try
		{
			xmlReader = axlReader.ReadSubtree();
			xmlReader.ReadStartElement();
			while (xmlReader.NodeType == XmlNodeType.Element)
			{
				string name = xmlReader.Name;
				if (name != "If" && name != "ElseIf" && name != "Else")
				{
					ULS.SendTraceTag(880441140u, ULSCat.msoulscat_ACCSRV14_Data, ULSTraceLevel.Unexpected, "<If />, <ElseIf /> or <Else /> elements are expected inside <ConditionalBlock />");
					throw new MacroCompilationException(AccessServerMessageId.MacroCompilationException_InvalidAxl);
				}
				Activity item = AxlFragmentCompiler.GetFragmentCompiler(name).CompileXmlChunk(context, xmlReader);
				ifElseActivity.Activities.Add(item);
			}
		}
		finally
		{
			xmlReader?.Close();
		}
		axlReader.ReadEndElement();
		return ifElseActivity;
	}
}
