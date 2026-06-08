using System;
using System.Text;
using Microsoft.Office.Server.Diagnostics;

namespace Microsoft.Office.InfoPath.Server.Util;

internal sealed class ViewScriptVariableDispenser
{
	private int _lastVariable;

	private string _variablePrefix;

	internal string VariablePrefix => _variablePrefix;

	internal ViewScriptVariableDispenser(string variablePrefix)
	{
		_variablePrefix = variablePrefix;
	}

	internal string CreateVariable()
	{
		_lastVariable++;
		return "_" + _variablePrefix + "_" + GeneratedBase36Id(_lastVariable);
	}

	internal static string GeneratedBase36Id(int id)
	{
		if (id < 0)
		{
			ULS.ShipAssertTag(1831958582u, ULSCat.msoulscat_formservices_runtime, false, "Invalid id. Id can't be a negative number.");
			throw new ArgumentException(string.Empty, "id");
		}
		StringBuilder stringBuilder = new StringBuilder(4);
		while (id >= 26)
		{
			id -= 26;
			int num = id % 36;
			char value = ((num >= 26) ? ((char)(48 + num - 26)) : ((char)(97 + num)));
			stringBuilder.Insert(0, value);
			id /= 36;
		}
		char value2 = (char)(97 + id);
		stringBuilder.Insert(0, value2);
		return stringBuilder.ToString();
	}
}
