using System.Collections.Generic;
using System.Linq;
using System.Web.UI.WebControls;
using System.Workflow.ComponentModel;
using System.Workflow.ComponentModel.Compiler;
using Microsoft.Office.Access.Server.Macro.Execution;

namespace Microsoft.Office.Access.Server.Macro.Runtime;

public class ReferencedMacroSequenceActivity : BaseAccessServicesSequenceActivity
{
	public static DependencyProperty ReferencedMacroNameProperty = DependencyProperty.Register("ReferencedMacroName", typeof(string), typeof(ReferencedMacroSequenceActivity));

	public static DependencyProperty ParameterValuesProperty = DependencyProperty.Register("ParameterValues", typeof(string), typeof(ReferencedMacroSequenceActivity));

	public static DependencyProperty WhereConditionProperty = DependencyProperty.Register("WhereCondition", typeof(string), typeof(ReferencedMacroSequenceActivity));

	private bool m_disposed;

	private string m_referencedMacroFullName;

	private string m_referencedTableName;

	public string ReferencedMacroFullName
	{
		get
		{
			return m_referencedMacroFullName;
		}
		set
		{
			m_referencedMacroFullName = value;
		}
	}

	public string ReferencedTableName
	{
		get
		{
			return m_referencedTableName;
		}
		set
		{
			m_referencedTableName = value;
		}
	}

	[ValidationOption(ValidationOption.Required)]
	public string ReferencedMacroName
	{
		get
		{
			return (string)GetValue(ReferencedMacroNameProperty);
		}
		set
		{
			SetValue(ReferencedMacroNameProperty, value);
		}
	}

	[ValidationOption(ValidationOption.Required)]
	public string ParameterValues
	{
		get
		{
			return (string)GetValue(ParameterValuesProperty);
		}
		set
		{
			SetValue(ParameterValuesProperty, value);
		}
	}

	protected override ActivityExecutionStatus OnStart(ActivityExecutionContext executionContext)
	{
		Dictionary<string, object> parameters = null;
		IEqualityComparer<string> comparer = base.__MacroExecutionContext.Stack.Peek().Locals.Comparer;
		if (!string.IsNullOrEmpty(ParameterValues))
		{
			List<Parameter> source = MacroAxlParserHelper.ParseParameters(ParameterValues);
			ExpressionContext expressionContext = new ExpressionContext(base.__Context.Web, base.__MacroExecutionContext);
			parameters = source.ToDictionary((Parameter par) => par.Name, (Parameter par) => MacroExecutionContext.EvaluateExpression(expressionContext, par.DefaultValue.Trim()), comparer);
		}
		base.__MacroExecutionContext.Stack.Peek().ReturnVarsReceived.Clear();
		MacroExecutionContextFrame macroExecutionContextFrame = new MacroExecutionContextFrame(parameters, comparer);
		macroExecutionContextFrame.OnErrorBehavior = base.__MacroExecutionContext.Stack.Peek().OnErrorBehavior;
		base.__MacroExecutionContext.Stack.Push(macroExecutionContextFrame);
		return ActivityExecutionStatus.Executing;
	}

	protected override void OnStop()
	{
		MacroExecutionContextFrame macroExecutionContextFrame = base.__MacroExecutionContext.Stack.Pop();
		if (macroExecutionContextFrame.NextInstructionBehavior == NextInstructionBehavior.ExitAllMacros)
		{
			base.__MacroExecutionContext.Stack.Peek().NextInstructionBehavior = NextInstructionBehavior.ExitAllMacros;
		}
		if (macroExecutionContextFrame.NextInstructionBehavior == NextInstructionBehavior.ExitLoop)
		{
			base.__MacroExecutionContext.Stack.Peek().NextInstructionBehavior = NextInstructionBehavior.ExitLoop;
		}
		base.__MacroExecutionContext.Stack.Peek().ReturnVarsReceived = macroExecutionContextFrame.ReturnVarsBlock;
	}

	protected override void Dispose(bool disposing)
	{
		if (!m_disposed)
		{
			m_disposed = true;
		}
		base.Dispose(disposing);
	}
}
