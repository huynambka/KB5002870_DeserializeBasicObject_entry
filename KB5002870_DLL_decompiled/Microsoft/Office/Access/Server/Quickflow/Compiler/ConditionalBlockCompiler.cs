using System.CodeDom;
using System.Collections.Generic;
using System.Workflow.Activities.Rules;
using System.Xml;
using Microsoft.Office.Access.Server.Macro;
using Microsoft.Office.Access.Server.Quickflow.Runtime;
using Microsoft.Office.Server.Diagnostics;

namespace Microsoft.Office.Access.Server.Quickflow.Compiler;

internal class ConditionalBlockCompiler : QuickflowCompilerBase
{
	public override List<CodeStatement> CompileXmlChunk(XmlReader axlReader, QuickflowCompilationContext compilationContext)
	{
		List<CodeStatement> result = CompileCondition(axlReader, compilationContext);
		ConditionalBlockStackFrame conditionalBlockStackFrame = compilationContext.ConditionalBlocksStack.Pop();
		RuleSet[] array = conditionalBlockStackFrame.RuleSetsStack.ToArray();
		RuleSet[] array2 = array;
		foreach (RuleSet item in array2)
		{
			compilationContext.RuleSets.Add(item);
		}
		return result;
	}

	internal static CodeStatement GenerateRulesetCall(string rulesetName)
	{
		CodeExpressionStatement codeExpressionStatement = new CodeExpressionStatement();
		CodeMethodInvokeExpression codeMethodInvokeExpression = new CodeMethodInvokeExpression();
		codeMethodInvokeExpression.Parameters.Add(new CodePrimitiveExpression(rulesetName));
		codeMethodInvokeExpression.Method.MethodName = "ExecuteRuleset";
		codeMethodInvokeExpression.Method.TargetObject = new CodeThisReferenceExpression();
		codeExpressionStatement.Expression = codeMethodInvokeExpression;
		return codeExpressionStatement;
	}

	internal static CodeExpression CompileConditionEvaluation(string condition)
	{
		CodeBinaryOperatorExpression codeBinaryOperatorExpression = new CodeBinaryOperatorExpression();
		codeBinaryOperatorExpression.Operator = CodeBinaryOperatorType.ValueEquality;
		CodeMethodInvokeExpression codeMethodInvokeExpression = new CodeMethodInvokeExpression();
		CodeThisReferenceExpression value = new CodeThisReferenceExpression();
		CodePrimitiveExpression codePrimitiveExpression = new CodePrimitiveExpression();
		codePrimitiveExpression.Value = condition;
		CodeTypeReferenceExpression codeTypeReferenceExpression = new CodeTypeReferenceExpression();
		codeTypeReferenceExpression.Type = new CodeTypeReference(typeof(QuickflowRuntime), CodeTypeReferenceOptions.GenericTypeParameter);
		codeMethodInvokeExpression.Method.MethodName = "EvaluateIfCondition";
		codeMethodInvokeExpression.Method.TargetObject = codeTypeReferenceExpression;
		codeMethodInvokeExpression.Parameters.Add(value);
		codeMethodInvokeExpression.Parameters.Add(codePrimitiveExpression);
		codeBinaryOperatorExpression.Left = codeMethodInvokeExpression;
		codeBinaryOperatorExpression.Right = new CodePrimitiveExpression(true);
		return codeBinaryOperatorExpression;
	}

	private static List<CodeStatement> CompileCondition(XmlReader axlReader, QuickflowCompilationContext compilationContext)
	{
		XmlReader xmlReader = null;
		ConditionalBlockStackFrame item = new ConditionalBlockStackFrame();
		compilationContext.ConditionalBlocksStack.Push(item);
		List<CodeStatement> result = null;
		try
		{
			xmlReader = axlReader.ReadSubtree();
			xmlReader.ReadStartElement();
			int num = 0;
			while (xmlReader.NodeType == XmlNodeType.Element)
			{
				string name = xmlReader.Name;
				if (num == 0 && name != "If")
				{
					ULS.SendTraceTag(880441194u, ULSCat.msoulscat_ACCSRV14_Data, ULSTraceLevel.Unexpected, "First clause in ConditionalBlock is expected to be If");
					throw new MacroCompilationException(AccessServerMessageId.MacroCompilationException_UnexpectedAxlElement, name);
				}
				if (num > 0 && name != "ElseIf" && name != "Else")
				{
					ULS.SendTraceTag(880441195u, ULSCat.msoulscat_ACCSRV14_Data, ULSTraceLevel.Unexpected, "Second and consequitive clauses in ConditionalBlock is expected to be ElseIf or Else");
					throw new MacroCompilationException(AccessServerMessageId.MacroCompilationException_UnexpectedAxlElement, name);
				}
				if (num == 0)
				{
					result = QuickflowCompilerBase.QuickflowCompilers[name].CompileXmlChunk(xmlReader, compilationContext);
				}
				else
				{
					QuickflowCompilerBase.QuickflowCompilers[name].CompileXmlChunk(xmlReader, compilationContext);
				}
				num++;
			}
		}
		finally
		{
			xmlReader?.Close();
		}
		axlReader.ReadEndElement();
		return result;
	}
}
