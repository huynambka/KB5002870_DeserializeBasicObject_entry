using System.CodeDom;
using System.Collections.Generic;
using System.Workflow.Activities.Rules;
using System.Xml;
using Microsoft.Office.Access.Server.Macro;
using Microsoft.Office.Server.Diagnostics;

namespace Microsoft.Office.Access.Server.Quickflow.Compiler;

internal class ElseCompiler : QuickflowCompilerBase
{
	public override List<CodeStatement> CompileXmlChunk(XmlReader axlReader, QuickflowCompilationContext compilationContext)
	{
		CodeConditionStatement item = new CodeConditionStatement();
		List<CodeStatement> list = new List<CodeStatement>();
		list.Add(item);
		string text = null;
		axlReader.ReadStartElement();
		if (axlReader.Name == "Condition")
		{
			XmlReader xmlReader = null;
			try
			{
				xmlReader = axlReader.ReadSubtree();
				xmlReader.ReadStartElement();
				text = xmlReader.Value;
			}
			finally
			{
				if (xmlReader != null)
				{
					xmlReader.Close();
					axlReader.ReadEndElement();
				}
			}
		}
		string name = axlReader.Name;
		QuickflowCompilerBase quickflowCompilerBase = QuickflowCompilerBase.QuickflowCompilers[name];
		if (text != null)
		{
			ULS.SendTraceTag(880441197u, ULSCat.msoulscat_ACCSRV14_Data, ULSTraceLevel.Unexpected, "Condition is not allowed in Else clause.");
			throw new MacroCompilationException(AccessServerMessageId.MacroCompilationException_UnexpectedAxlElement, text);
		}
		List<CodeStatement> list2 = quickflowCompilerBase.CompileXmlChunk(axlReader, compilationContext);
		RuleSet ruleSet = compilationContext.ConditionalBlocksStack.Peek().RuleSetsStack.Peek();
		Rule[] array = new Rule[1];
		ruleSet.Rules.CopyTo(array, 0);
		Rule rule = array[0];
		foreach (CodeStatement item2 in list2)
		{
			rule.ElseActions.Add(new RuleStatementAction(item2));
		}
		axlReader.ReadEndElement();
		return null;
	}
}
