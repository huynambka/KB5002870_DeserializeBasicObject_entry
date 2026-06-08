using System;
using System.Collections;
using System.Collections.Generic;
using System.Reflection;
using Microsoft.Office.InfoPath.Server.Diagnostics;
using Microsoft.Office.InfoPath.Server.Resources;
using Microsoft.Office.Server.Diagnostics;

namespace Microsoft.Office.InfoPath.Server.Converter;

internal class DetectMemberVariables : RuleBase
{
	internal const string RuleName = "DetectMemberVariables";

	private static readonly Dictionary<string, string> AllowList = CreateAllowList();

	internal override string Name => InfoPathResourceManager.GetString(InfoPathResourceManager.Ids.FxCopDetectMemberVariablesRuleName);

	private static Dictionary<string, string> CreateAllowList()
	{
		Dictionary<string, string> dictionary = new Dictionary<string, string>(StringComparer.Ordinal);
		dictionary.Add("Application", typeof(Application).FullName);
		dictionary.Add("EventManager", typeof(EventManager).FullName);
		dictionary.Add("__ENCList", typeof(ArrayList).FullName);
		return dictionary;
	}

	public DetectMemberVariables(string startupClassName, CompatibilityLevel compatLevel, Assembly assembly)
		: base(startupClassName, compatLevel, assembly)
	{
	}

	internal override void Check(MethodBase method, ICollection<Problem> problems)
	{
	}

	internal override void Check(FieldInfo field, ICollection<Problem> problems)
	{
		if (!(field != null) || !field.DeclaringType.IsClass || (!field.FieldType.IsValueType && !field.FieldType.IsClass) || !DefinedInStartupClass(field) || _problemCount >= 10)
		{
			return;
		}
		foreach (KeyValuePair<string, string> allow in AllowList)
		{
			if (field.Name == allow.Key && field.FieldType.FullName == allow.Value)
			{
				return;
			}
		}
		if (!field.IsLiteral && !IsDelegate(field))
		{
			Problem problem = new Problem("DetectMemberVariables", FieldFullName(field));
			problem.SourceFile = _currentModuleName;
			problem.MessageLevel = ((base.CompatLevel == CompatibilityLevel.FailClientOnlyCode) ? Problem.MessageLevels.Error : Problem.MessageLevels.Warning);
			problems.Add(problem);
			_problemCount++;
			InfoPathSqm.IncrementOne(SQMDP.DATAID_IFSBLSCANUSEOFMEMBERVARS);
		}
	}

	private static string[] FieldFullName(FieldInfo field)
	{
		return new string[1] { field.DeclaringType.FullName + "." + field.Name };
	}

	private static bool IsDelegate(FieldInfo field)
	{
		Type type = field.FieldType;
		while (type != null)
		{
			if (type == typeof(Delegate))
			{
				return true;
			}
			type = type.BaseType;
		}
		return false;
	}

	private bool DefinedInStartupClass(FieldInfo member)
	{
		if (!member.DeclaringType.IsClass)
		{
			return false;
		}
		Type type = member.DeclaringType;
		while (type != null)
		{
			try
			{
				if (type.FullName == _startupClassName)
				{
					return true;
				}
			}
			catch (ArgumentNullException)
			{
				return false;
			}
			type = ((!type.BaseType.IsClass) ? null : type.BaseType);
		}
		return false;
	}
}
