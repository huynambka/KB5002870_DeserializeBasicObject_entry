using System.Collections.Generic;
using System.Workflow.ComponentModel;
using System.Xml;
using Microsoft.Office.Access.Server.Macro.Runtime;

namespace Microsoft.Office.Access.Server.Macro.Compiler;

internal abstract class AxlFragmentCompiler
{
	private static Dictionary<string, AxlFragmentCompiler> s_fragmentCompilers = new Dictionary<string, AxlFragmentCompiler>
	{
		{
			"DataMacro",
			new MacroFragmentCompiler()
		},
		{
			"Statements",
			new StatementsFragmentCompiler()
		},
		{
			"StatementGroup",
			new StatementGroupCompiler()
		},
		{
			"Action",
			new ActionFragmentCompiler()
		},
		{
			"Comment",
			new CommentCompiler()
		},
		{
			"If",
			new IfElseFragmentCompiler()
		},
		{
			"ElseIf",
			new IfElseFragmentCompiler()
		},
		{
			"Else",
			new IfElseFragmentCompiler()
		},
		{
			"ConditionalBlock",
			new ConditionalBlockCompiler()
		},
		{
			"CreateRecord",
			new CreateRecordFragmentCompiler()
		},
		{
			"ForEachRecord",
			new ForEachRecordCompiler()
		},
		{
			"LookUpRecord",
			new LookupRecordCompiler()
		},
		{
			"EditRecord",
			new EditRecordCompiler()
		}
	};

	public AxlFragmentCompiler()
	{
	}

	public abstract Activity CompileXmlChunk(AxlMacroCompilationContext context, XmlReader axlReader);

	internal static AxlFragmentCompiler GetFragmentCompiler(string fragment)
	{
		if (s_fragmentCompilers.ContainsKey(fragment))
		{
			return s_fragmentCompilers[fragment];
		}
		if (string.Equals(fragment, "Comment"))
		{
			return null;
		}
		throw new MacroCompilationException(AccessServerMessageId.MacroCompilationException_InvalidAction, fragment);
	}

	internal static T CreateSequenceActivity<T>(AxlMacroCompilationContext context) where T : BaseAccessServicesSequenceActivity, new()
	{
		T result = new T();
		string nextActivityID = context.GetNextActivityID();
		result.Name = nextActivityID;
		DependencyProperty _ContextProperty = BaseAccessServicesSequenceActivity.__ContextProperty;
		ActivityBind bind = new ActivityBind(((Activity)(object)context.RootActivity).Name, "__context");
		result.SetBinding(_ContextProperty, bind);
		DependencyProperty _MacroExecutionContextProperty = BaseAccessServicesSequenceActivity.__MacroExecutionContextProperty;
		ActivityBind bind2 = new ActivityBind(((Activity)(object)context.RootActivity).Name, "__macroExecutionContext");
		result.SetBinding(_MacroExecutionContextProperty, bind2);
		return result;
	}

	internal static T CreateActionActivity<T>(AxlMacroCompilationContext context) where T : BaseAccessServicesActionActivity, new()
	{
		T result = new T();
		string nextActivityID = context.GetNextActivityID();
		result.Name = nextActivityID;
		DependencyProperty _ContextProperty = BaseAccessServicesActionActivity.__ContextProperty;
		ActivityBind bind = new ActivityBind(((Activity)(object)context.RootActivity).Name, "__context");
		result.SetBinding(_ContextProperty, bind);
		DependencyProperty _MacroExecutionContextProperty = BaseAccessServicesActionActivity.__MacroExecutionContextProperty;
		ActivityBind bind2 = new ActivityBind(((Activity)(object)context.RootActivity).Name, "__macroExecutionContext");
		result.SetBinding(_MacroExecutionContextProperty, bind2);
		return result;
	}
}
