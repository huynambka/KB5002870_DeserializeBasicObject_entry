using System;
using System.Collections.Generic;
using System.Reflection;
using Microsoft.Office.InfoPath.Server.Resources;

namespace Microsoft.Office.InfoPath.Server.Converter;

internal class DetectUnsupportedFunctions : RuleBase
{
	internal const string RuleName = "DetectUnsupportedFunction";

	private static readonly string[] UnsupportedFunctions = new string[4] { "Microsoft.VisualBasic.Interaction.MsgBox", "System.Threading.Thread.#ctor", "System.Threading.Timer.#ctor", "System.ComponentModel.BackgroundWorker.#ctor" };

	internal override string Name => InfoPathResourceManager.GetString(InfoPathResourceManager.Ids.FxCopDetectUnsupportedFunctionsRuleName);

	public DetectUnsupportedFunctions(string startupClassName, CompatibilityLevel compatLevel, Assembly assembly)
		: base(startupClassName, compatLevel, assembly)
	{
	}

	internal override void Check(FieldInfo field, ICollection<Problem> problems)
	{
	}

	internal override void Check(MethodBase method, ICollection<Problem> problems)
	{
		string text = BusinessLogicScanner.MethodFullName(method);
		if (_problemCount >= 10)
		{
			return;
		}
		for (int i = 0; i < UnsupportedFunctions.Length; i++)
		{
			if (text.StartsWith(UnsupportedFunctions[i], StringComparison.Ordinal))
			{
				Problem problem = new Problem("DetectUnsupportedFunction", text);
				problem.SourceFile = _currentModuleName;
				problem.MessageLevel = ((base.CompatLevel == CompatibilityLevel.FailClientOnlyCode) ? Problem.MessageLevels.Error : Problem.MessageLevels.Warning);
				problems.Add(problem);
				_problemCount++;
			}
		}
	}
}
