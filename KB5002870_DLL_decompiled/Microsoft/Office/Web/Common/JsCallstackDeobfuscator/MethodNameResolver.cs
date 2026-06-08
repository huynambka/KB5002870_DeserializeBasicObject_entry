using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.Office.Web.Common.Util;

namespace Microsoft.Office.Web.Common.JsCallstackDeobfuscator;

internal class MethodNameResolver
{
	private readonly Dictionary<string, IObfuscatedMethodNamesMap> _obfuscatedMethodNamesMaps;

	private readonly Dictionary<string, IMethodPositionToNameMap> _methodPositionToNameMaps;

	public MethodNameResolver(IDictionary<string, IObfuscatedMethodNamesMap> obfuscatedMethodNamesMaps, IDictionary<string, IMethodPositionToNameMap> methodPositionToNameMaps)
	{
		_obfuscatedMethodNamesMaps = new Dictionary<string, IObfuscatedMethodNamesMap>(obfuscatedMethodNamesMaps, StringComparer.OrdinalIgnoreCase);
		_methodPositionToNameMaps = new Dictionary<string, IMethodPositionToNameMap>(methodPositionToNameMaps, StringComparer.OrdinalIgnoreCase);
	}

	public bool TryGetMethodNameFromScriptPosition(string fileName, int lineNumber, int column, out string deobfuscatedName)
	{
		if (_methodPositionToNameMaps.TryGetValue(FileUtil.StripFileExtension(fileName), out var value) && value.TryGetObfuscatedNamesFromPosition(lineNumber, column, out var obfuscatedNames))
		{
			if (obfuscatedNames != null && obfuscatedNames.Count != 0)
			{
				foreach (string item in obfuscatedNames)
				{
					if (TryGetMethodNameFromObfuscatedName(item, out deobfuscatedName))
					{
						return true;
					}
				}
				deobfuscatedName = obfuscatedNames.First();
				return true;
			}
			Log.ShipAssertTag(6099714u, (LogCategory)385, condition: false, "ObfuscatedNames collection is null or empty");
		}
		deobfuscatedName = null;
		return false;
	}

	public bool TryGetMethodNameFromObfuscatedName(string obfuscatedName, out string deobfuscatedName)
	{
		foreach (IObfuscatedMethodNamesMap value in _obfuscatedMethodNamesMaps.Values)
		{
			if (value.TryGetDeobfuscatedName(obfuscatedName, out deobfuscatedName))
			{
				return true;
			}
			if (obfuscatedName.Split('.').Length > 2 && !obfuscatedName.Contains(".prototype."))
			{
				string obfuscatedName2 = obfuscatedName.Insert(obfuscatedName.LastIndexOf("."), ".prototype");
				if (value.TryGetDeobfuscatedName(obfuscatedName2, out deobfuscatedName))
				{
					return true;
				}
			}
		}
		deobfuscatedName = obfuscatedName;
		return false;
	}
}
