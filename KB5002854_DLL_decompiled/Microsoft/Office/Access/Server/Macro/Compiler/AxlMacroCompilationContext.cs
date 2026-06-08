using System;
using System.Collections.Generic;
using System.Globalization;
using System.Web.UI.WebControls;
using System.Workflow.Activities.Rules;
using System.Workflow.ComponentModel;
using Microsoft.Office.Access.Server.Data;
using Microsoft.Office.Access.Server.Macro.Execution;
using Microsoft.SharePoint.WorkflowActions;

namespace Microsoft.Office.Access.Server.Macro.Compiler;

internal class AxlMacroCompilationContext : IDisposable
{
	private const int AllowedCallDepth = 20;

	private bool m_disposed;

	private int m_maxActivityID;

	private RootWorkflowActivityWithData m_rootActivity;

	private RuleDefinitions m_rulesDefinitions;

	private List<KeyValuePair> m_macrosCallStack;

	private DataMacro m_dataMacro;

	private int m_forEachRecordCount;

	public RuleDefinitions RulesDefinitions => m_rulesDefinitions;

	public DataMacro DataMacro => m_dataMacro;

	public RootWorkflowActivityWithData RootActivity
	{
		get
		{
			return m_rootActivity;
		}
		set
		{
			m_rootActivity = value;
		}
	}

	public List<Parameter> TopMacroParameters
	{
		get
		{
			return (List<Parameter>)m_macrosCallStack[TopCallStackEntryIndex].Value;
		}
		set
		{
			KeyValuePair value2 = m_macrosCallStack[TopCallStackEntryIndex];
			value2.Value = value;
			m_macrosCallStack[TopCallStackEntryIndex] = value2;
		}
	}

	internal int ForEachRecordCount
	{
		get
		{
			return m_forEachRecordCount;
		}
		set
		{
			m_forEachRecordCount = value;
		}
	}

	private int TopCallStackEntryIndex => m_macrosCallStack.Count - 1;

	public AxlMacroCompilationContext(DataMacro dataMacro)
	{
		m_rulesDefinitions = new RuleDefinitions();
		m_macrosCallStack = new List<KeyValuePair>(20);
		m_dataMacro = dataMacro;
	}

	public void AddMacroToCompilationStack(string entityName, string macroName)
	{
		if (m_macrosCallStack.Count >= 20)
		{
			throw new MacroCompilationException(AccessServerMessageId.MacroCompilationException_MacroCallStackDepthExceeded);
		}
		string text = MacroExecutionHelper.FormatFullObjectName(entityName, macroName);
		foreach (KeyValuePair item in m_macrosCallStack)
		{
			if (((string)item.Key).Equals(text, StringComparison.CurrentCultureIgnoreCase))
			{
				throw new MacroCompilationException(AccessServerMessageId.MacroCompilationException_Recursion, text);
			}
		}
		m_macrosCallStack.Add(new KeyValuePair
		{
			Key = text,
			Value = null
		});
	}

	public string PopTopMacroFromCompilationStack()
	{
		KeyValuePair keyValuePair = m_macrosCallStack[TopCallStackEntryIndex];
		m_macrosCallStack.RemoveAt(TopCallStackEntryIndex);
		return (string)keyValuePair.Key;
	}

	public string GetNextActivityID()
	{
		m_maxActivityID++;
		return string.Format(CultureInfo.InvariantCulture, "ID_{0}_{1}", new object[2] { m_dataMacro.EncodedMacroName, m_maxActivityID });
	}

	public void Dispose()
	{
		if (!m_disposed)
		{
			((DependencyObject)(object)m_rootActivity).Dispose();
			m_disposed = true;
		}
		GC.SuppressFinalize(this);
	}
}
