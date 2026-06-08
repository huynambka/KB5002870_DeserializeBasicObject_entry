using System;
using System.Collections.Generic;
using Microsoft.SharePoint;

namespace Microsoft.Office.Access.Server.Macro.Runtime;

[Serializable]
internal class MacroErrorItemStackEntry : ItemStackEntryBase
{
	private const string DescriptionFieldName = "Description";

	private const string NumberFieldName = "Number";

	private const string MacroNameFieldName = "MacroName";

	private const string ArgumentsFieldName = "Arguments";

	private const string ActionNameFieldName = "ActionName";

	private Dictionary<string, object> m_values;

	private bool m_isUnhandledError;

	internal bool IsError => !string.IsNullOrEmpty(MacroName);

	internal bool IsUnhandledError => m_isUnhandledError;

	internal int Number => (int)m_values["Number"];

	internal string MacroName => (string)m_values["MacroName"];

	internal string ActionName => (string)m_values["ActionName"];

	internal string ActionArguments => (string)m_values["Arguments"];

	internal string ErrorMessage => (string)m_values["Description"];

	public MacroErrorItemStackEntry(StringComparer comparer)
		: base(null, "MacroError")
	{
		m_values = new Dictionary<string, object>(comparer);
		m_values.Add("Number", 0);
		m_values.Add("MacroName", null);
		m_values.Add("Description", null);
		m_values.Add("Arguments", null);
		m_values.Add("ActionName", null);
	}

	internal void ClearError()
	{
		m_values["MacroName"] = null;
		m_values["Number"] = 0;
		m_values["Arguments"] = null;
		m_values["ActionName"] = null;
		m_values["Description"] = null;
		m_isUnhandledError = false;
	}

	internal void MarkErrorAsHandled()
	{
		m_isUnhandledError = false;
	}

	internal void RaiseError(string macroName, MacroExecutionException exception)
	{
		m_values["MacroName"] = macroName;
		m_values["Number"] = exception.ErrorNumber;
		m_values["Arguments"] = exception.ActionArguments;
		m_values["ActionName"] = exception.ActionName;
		m_values["Description"] = exception.Message;
		m_isUnhandledError = !string.IsNullOrEmpty(macroName);
	}

	internal bool CanErrorBeStopped()
	{
		return Number != -20341;
	}

	internal override bool TryGetFieldValue(SPWeb web, string fieldName, out object result)
	{
		return m_values.TryGetValue(fieldName, out result);
	}
}
