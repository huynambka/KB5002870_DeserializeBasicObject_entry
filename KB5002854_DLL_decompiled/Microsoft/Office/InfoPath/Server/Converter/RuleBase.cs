using System.Collections.Generic;
using System.Reflection;

namespace Microsoft.Office.InfoPath.Server.Converter;

internal abstract class RuleBase
{
	internal enum CompatibilityLevel
	{
		FailClientOnlyCode,
		AllowClientOnlyCode
	}

	internal const int MaxProblemCount = 10;

	protected string _currentModuleName;

	protected int _problemCount;

	protected string _startupClassName;

	private CompatibilityLevel _compatibilityLevel;

	protected CompatibilityLevel CompatLevel => _compatibilityLevel;

	internal int ProblemCount => _problemCount;

	internal abstract string Name { get; }

	protected RuleBase(string startupClassName, CompatibilityLevel compatLevel, Assembly assembly)
	{
		_startupClassName = startupClassName;
		_compatibilityLevel = compatLevel;
		_currentModuleName = assembly.Location;
	}

	internal abstract void Check(MethodBase method, ICollection<Problem> problems);

	internal abstract void Check(FieldInfo field, ICollection<Problem> problems);
}
