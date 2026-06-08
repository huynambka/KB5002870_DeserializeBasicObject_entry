using System;
using System.Globalization;

namespace Microsoft.AnalysisServices.BackEnd;

internal sealed class CodeParser : IDisposable
{
	private const string CREATE_MEASURE = "CREATE MEASURE";

	private const string CREATE_MEMBER = "CREATE MEMBER";

	private const string CREATE_KPI = "CREATE KPI";

	private CultureInfo CultureInfo;

	internal string ScriptText { get; private set; }

	internal CodeParser(CultureInfo cultureInfo)
	{
		CultureInfo = cultureInfo;
	}

	void IDisposable.Dispose()
	{
		ScriptText = string.Empty;
	}

	internal void Dispose()
	{
		ScriptText = string.Empty;
	}

	internal bool IsCreateMeasure(string statement)
	{
		return statement.StartsWith("CREATE MEASURE", StringComparison.OrdinalIgnoreCase);
	}

	internal bool IsCreateMember(string statement)
	{
		return statement.StartsWith("CREATE MEMBER", StringComparison.OrdinalIgnoreCase);
	}

	internal bool IsCreateKpi(string statement)
	{
		return statement.StartsWith("CREATE KPI", StringComparison.OrdinalIgnoreCase);
	}

	internal CodeCalculatedMeasure GetCodeCalculatedMeasure(string statement)
	{
		return new CodeCalculatedMeasure();
	}

	internal CodeScript Parse(string commandText)
	{
		return Parse(commandText, null);
	}

	internal CodeScript Parse(string commandText, object[] inParams)
	{
		if (string.IsNullOrEmpty(commandText))
		{
			return null;
		}
		CodeScript codeScript = new CodeScript();
		ScriptText = commandText;
		commandText = commandText.Replace("----------------------------------------------------------\n-- PowerPivot measures command (do not modify manually) --\n----------------------------------------------------------\n", "").Replace("\r", "").Replace("\n", "");
		string value = commandText.Trim(';');
		codeScript.Statements.Add(value);
		return codeScript;
	}

	internal string ParseExpression(string commandText)
	{
		string result = null;
		commandText = commandText.Replace("----------------------------------------------------------\n-- PowerPivot measures command (do not modify manually) --\n----------------------------------------------------------\n", "").Replace("\r", "").Replace("\n", "");
		string[] array = commandText.Split(';');
		string[] array2 = array;
		foreach (string text in array2)
		{
			if (text.StartsWith("CREATE MEASURE", StringComparison.OrdinalIgnoreCase))
			{
				int num = text.IndexOf('=');
				int num2 = text.Length - 1;
				if (num > 0 && num2 > 0 && num2 > num)
				{
					result = commandText.Substring(num + 1, num2 - num);
					break;
				}
			}
		}
		return result;
	}
}
