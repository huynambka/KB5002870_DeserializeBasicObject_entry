using System;
using System.Reflection;

namespace Microsoft.SharePoint;

[Serializable]
internal class BinAssemblyInfo
{
	private string _assemblyString;

	private string _assemblyFullName;

	private string _codeBase;

	[NonSerialized]
	private Assembly _assembly;

	[NonSerialized]
	private bool _haveAttemptedLoadingAssembly;

	internal string AssemblyString => _assemblyString;

	internal string AssemblyFullName => _assemblyFullName;

	internal string CodeBase => _codeBase;

	internal Assembly Assembly
	{
		get
		{
			return _assembly;
		}
		set
		{
			_assembly = value;
		}
	}

	internal bool HaveAttemptedLoadingAssembly
	{
		get
		{
			return _haveAttemptedLoadingAssembly;
		}
		set
		{
			_haveAttemptedLoadingAssembly = value;
		}
	}

	internal BinAssemblyInfo(string assemblyString, string assemblyFullName, string codeBase)
	{
		_assemblyString = assemblyString;
		_assemblyFullName = assemblyFullName;
		_codeBase = codeBase;
	}
}
