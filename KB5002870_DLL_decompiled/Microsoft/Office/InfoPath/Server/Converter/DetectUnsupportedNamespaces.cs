using System.Collections.Generic;
using System.Reflection;
using Microsoft.Office.InfoPath.Server.Diagnostics;
using Microsoft.Office.InfoPath.Server.Resources;
using Microsoft.Office.Server.Diagnostics;

namespace Microsoft.Office.InfoPath.Server.Converter;

internal class DetectUnsupportedNamespaces : RuleBase
{
	internal const string RuleName = "DetectUnsupportedNamespaces";

	internal override string Name => InfoPathResourceManager.GetString(InfoPathResourceManager.Ids.FxCopDetectUnsupportedNamespacesRuleName);

	public DetectUnsupportedNamespaces(string startupClassName, CompatibilityLevel compatLevel, Assembly assembly)
		: base(startupClassName, compatLevel, assembly)
	{
	}

	internal override void Check(FieldInfo field, ICollection<Problem> problems)
	{
		VerifyNamespace(field.FieldType.Namespace, field.Name, problems);
	}

	internal override void Check(MethodBase method, ICollection<Problem> problems)
	{
		VerifyNamespace(method.DeclaringType.Namespace, method.Name, problems);
	}

	private void VerifyNamespace(string ns, string nodeName, ICollection<Problem> problems)
	{
		if (_problemCount < 10 && ns.Contains("System.Windows.Forms"))
		{
			Problem problem = new Problem("DetectUnsupportedNamespaces", ns, nodeName);
			problem.SourceFile = _currentModuleName;
			problem.MessageLevel = ((base.CompatLevel == CompatibilityLevel.FailClientOnlyCode) ? Problem.MessageLevels.Error : Problem.MessageLevels.Warning);
			problems.Add(problem);
			_problemCount++;
			InfoPathSqm.IncrementOne(SQMDP.DATAID_IFSBLSCANUSEOFUIOPERATIONS);
		}
	}
}
