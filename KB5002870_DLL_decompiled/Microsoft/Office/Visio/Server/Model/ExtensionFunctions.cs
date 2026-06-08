using System;
using System.Collections.Generic;

namespace Microsoft.Office.Visio.Server.Model;

internal sealed class ExtensionFunctions
{
	private HashSet<string> functionDefs;

	internal void AddExtensionFunctionDef(string name)
	{
		if (functionDefs == null)
		{
			functionDefs = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
		}
		functionDefs.Add(name);
	}

	internal bool IsExtensionFunction(string name)
	{
		if (functionDefs != null)
		{
			return functionDefs.Contains(name);
		}
		return false;
	}
}
