using System.CodeDom;
using System.Collections.Generic;
using System.Xml;
using Microsoft.Office.Access.Server.Quickflow.Runtime;
using Microsoft.SharePoint.WorkflowActions;

namespace Microsoft.Office.Access.Server.Quickflow.Compiler;

internal abstract class QuickflowCompilerBase
{
	private static Dictionary<string, QuickflowCompilerBase> s_quickflowCompilers = new Dictionary<string, QuickflowCompilerBase>
	{
		{
			"DataMacro",
			new MacroCompiler()
		},
		{
			"Statements",
			new StatementsCompiler()
		},
		{
			"StatementGroup",
			new StatementGroupCompiler()
		},
		{
			"Action",
			new ActionCompiler()
		},
		{
			"ConditionalBlock",
			new ConditionalBlockCompiler()
		},
		{
			"If",
			new IfCompiler()
		},
		{
			"ElseIf",
			new ElseIfCompiler()
		},
		{
			"Else",
			new ElseCompiler()
		},
		{
			"Comment",
			new CommentCompiler()
		},
		{
			"LookUpRecord",
			new LookupRecordCompiler()
		}
	};

	internal static Dictionary<string, QuickflowCompilerBase> QuickflowCompilers => s_quickflowCompilers;

	internal static CodeExpressionStatement CompileQuickflowMethodCall(string methodName, List<object> arguments)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Expected O, but got Unknown
		CodeExpressionStatement codeExpressionStatement = new CodeExpressionStatement();
		CodeThisReferenceExpression value = new CodeThisReferenceExpression();
		WorkflowCodeTypeReferenceExpression val = new WorkflowCodeTypeReferenceExpression();
		((CodeTypeReferenceExpression)(object)val).Type = new CodeTypeReference(typeof(QuickflowRuntime));
		val.QualifiedName = typeof(QuickflowRuntime).AssemblyQualifiedName;
		CodeMethodInvokeExpression codeMethodInvokeExpression = new CodeMethodInvokeExpression();
		codeMethodInvokeExpression.Method.MethodName = methodName;
		codeMethodInvokeExpression.Method.TargetObject = (CodeExpression)(object)val;
		codeMethodInvokeExpression.Parameters.Add(value);
		if (arguments != null)
		{
			foreach (object argument in arguments)
			{
				CodePrimitiveExpression value2 = new CodePrimitiveExpression(argument);
				codeMethodInvokeExpression.Parameters.Add(value2);
			}
		}
		codeExpressionStatement.Expression = codeMethodInvokeExpression;
		return codeExpressionStatement;
	}

	public abstract List<CodeStatement> CompileXmlChunk(XmlReader axlReader, QuickflowCompilationContext compilationContext);
}
