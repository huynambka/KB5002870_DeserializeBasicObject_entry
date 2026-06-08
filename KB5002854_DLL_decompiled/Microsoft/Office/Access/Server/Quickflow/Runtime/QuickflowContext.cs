using System;
using System.Collections.Generic;
using System.Reflection;
using System.Workflow.Activities.Rules;
using System.Workflow.ComponentModel.Compiler;
using Microsoft.Office.Access.Server.Macro.Runtime;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint;

namespace Microsoft.Office.Access.Server.Quickflow.Runtime;

internal class QuickflowContext
{
	private class QuickflowTypeProvider : ITypeProvider, IServiceProvider
	{
		private static readonly Type[] s_knownTypes = new Type[1] { typeof(QuickflowRuntime) };

		public Assembly LocalAssembly => null;

		public ICollection<Assembly> ReferencedAssemblies => null;

		public IDictionary<object, Exception> TypeLoadErrors => null;

		public event EventHandler TypeLoadErrorsChanged;

		public event EventHandler TypesChanged;

		public Type GetType(string name)
		{
			return GetType(name, throwOnError: false);
		}

		public Type GetType(string name, bool throwOnError)
		{
			Type type = null;
			return Assembly.GetExecutingAssembly().GetType(name, throwOnError);
		}

		public Type[] GetTypes()
		{
			return s_knownTypes;
		}

		public object GetService(Type serviceType)
		{
			return null;
		}
	}

	private SPWeb m_web;

	private bool m_shouldStop;

	private bool m_exitLookupRecord;

	private OnErrorBehavior m_onErrorBehavior = OnErrorBehavior.OnErrorFail;

	private MacroExecutionContext m_execContext;

	private RuleDefinitions m_ruleDefinitions;

	private string m_macroName;

	public string MacroName => m_macroName;

	public QuickflowRuntime Runtime => null;

	public OnErrorBehavior OnErrorBehavior
	{
		get
		{
			return m_onErrorBehavior;
		}
		set
		{
			m_onErrorBehavior = value;
		}
	}

	internal SPWeb Web => m_web;

	internal bool ShouldStop
	{
		set
		{
			m_shouldStop = value;
		}
	}

	internal bool ExitLookupRecord
	{
		set
		{
			m_exitLookupRecord = value;
		}
	}

	internal bool ShouldExecute
	{
		get
		{
			if (!m_shouldStop)
			{
				return !m_exitLookupRecord;
			}
			return false;
		}
	}

	internal RuleDefinitions RuleDefinitions
	{
		get
		{
			return m_ruleDefinitions;
		}
		set
		{
			m_ruleDefinitions = value;
		}
	}

	internal MacroExecutionContext ExecContext
	{
		get
		{
			return m_execContext;
		}
		set
		{
			m_execContext = value;
		}
	}

	public QuickflowContext(SPList list, SPItemEventProperties properties, BeforeEventOperation beforeEventOperation, string macroName)
	{
		SPWeb parentWeb = list.ParentWeb;
		StringComparer comparer = StringComparer.Create(parentWeb.Locale, ignoreCase: true);
		m_execContext = new MacroExecutionContext(list.Title, comparer, beforeEventOperation);
		m_execContext.PushInitialFrame(comparer, null);
		m_macroName = macroName;
		ItemStackEntryBase item = new FieldValueItemStackEntry(parentWeb, "Old", properties.ListId, properties.ListItem);
		m_execContext.ItemStack.Push(item, isForEachRecord: false);
		ItemStackEntryBase item2 = new NewFieldValueItemStackEntry(parentWeb, list.Title, properties.ListId, properties.ListItem, properties.AfterProperties);
		m_web = parentWeb;
		m_execContext.ItemStack.Push(item2, isForEachRecord: false);
	}

	public void ExecuteRuleset(string rulesetName)
	{
		if (m_shouldStop)
		{
			return;
		}
		foreach (RuleSet ruleSet in m_ruleDefinitions.RuleSets)
		{
			if (ruleSet.Name.Equals(rulesetName, StringComparison.Ordinal))
			{
				RuleValidation validation = new RuleValidation(GetType(), new QuickflowTypeProvider());
				RuleExecution ruleExecution = new RuleExecution(validation, this);
				try
				{
					ruleSet.Execute(ruleExecution);
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(913272371u, ULSCat.msoulscat_ACCSRV14_Data, ULSTraceLevel.Unexpected, ex.Message);
					throw;
				}
			}
		}
	}
}
