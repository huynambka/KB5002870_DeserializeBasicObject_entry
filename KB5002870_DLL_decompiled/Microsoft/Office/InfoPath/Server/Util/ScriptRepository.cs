using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;

namespace Microsoft.Office.InfoPath.Server.Util;

internal sealed class ScriptRepository
{
	public enum VariableType
	{
		Local,
		Global
	}

	private TextWriter _writer;

	private ViewScriptVariableDispenser _variableDispenser;

	private List<string> _fixedVariables;

	private VariableType _outputVariableType;

	public VariableType OutputVariableType
	{
		get
		{
			return _outputVariableType;
		}
		set
		{
			_outputVariableType = value;
		}
	}

	internal ViewScriptVariableDispenser VariableDispenser => _variableDispenser;

	internal ScriptRepository(string variablePrefix)
	{
		_writer = new StringWriter(CultureInfo.InvariantCulture);
		_variableDispenser = new ViewScriptVariableDispenser(variablePrefix);
		_fixedVariables = new List<string>();
		_outputVariableType = VariableType.Local;
	}

	internal ScriptWriter GetScriptWriter()
	{
		return new ScriptWriter(_writer);
	}

	internal ScriptWriter RegisterFunction(string[] argumentNames, TextWriter textWriter, out string functionName)
	{
		functionName = _variableDispenser.CreateVariable();
		ScriptWriter scriptWriter = new ScriptWriter(textWriter);
		scriptWriter.OnClose += CloseFunction;
		scriptWriter.WriteLiteralStatement(ScriptWriter.Literal.Function);
		scriptWriter.WriteStartFunctionCall(functionName);
		if (argumentNames != null)
		{
			foreach (string variableName in argumentNames)
			{
				scriptWriter.WriteVariableReference(variableName);
			}
		}
		scriptWriter.WriteEndFunctionCall();
		scriptWriter.WriteStartScope();
		return scriptWriter;
	}

	private void CloseFunction(object sender, EventArgs e)
	{
		ScriptWriter scriptWriter = sender as ScriptWriter;
		scriptWriter.WriteEndScope();
	}

	internal ScriptWriter RegisterVariable(out string variableName)
	{
		variableName = _variableDispenser.CreateVariable();
		return RegisterVariableInternal(variableName);
	}

	internal ScriptWriter RegisterKnownVariable(string variableName)
	{
		if (ContainsKnownVariable(variableName))
		{
			return null;
		}
		_fixedVariables.Add(variableName);
		return RegisterVariableInternal(variableName);
	}

	internal bool ContainsKnownVariable(string variableName)
	{
		return _fixedVariables.Contains(variableName);
	}

	private ScriptWriter RegisterVariableInternal(string variableName)
	{
		ScriptWriter scriptWriter = new ScriptWriter(_writer);
		scriptWriter.OnClose += CloseVariable;
		if (OutputVariableType == VariableType.Local)
		{
			scriptWriter.WriteStartVariableDeclaration(variableName);
		}
		else if (OutputVariableType == VariableType.Global)
		{
			scriptWriter.WriteStartGlobalVariableDeclaration(variableName);
		}
		return scriptWriter;
	}

	private void CloseVariable(object sender, EventArgs e)
	{
		ScriptWriter scriptWriter = sender as ScriptWriter;
		scriptWriter.WriteEndVariableDeclaration();
	}

	internal ScriptRepository Clone(TextWriter newWriter)
	{
		ScriptRepository scriptRepository = new ScriptRepository(_variableDispenser.VariablePrefix);
		newWriter.Write(((StringWriter)_writer).GetStringBuilder().ToString());
		scriptRepository._fixedVariables = new List<string>(_fixedVariables.Count);
		scriptRepository._fixedVariables.AddRange(_fixedVariables);
		scriptRepository._variableDispenser = _variableDispenser;
		scriptRepository._writer = newWriter;
		return scriptRepository;
	}
}
