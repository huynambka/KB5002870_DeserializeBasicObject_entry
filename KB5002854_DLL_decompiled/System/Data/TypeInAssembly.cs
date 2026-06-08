using System.Reflection;

namespace System.Data;

public struct TypeInAssembly
{
	private string _typeName;

	private AssemblyName _assemblyName;

	public string TypeNameText
	{
		get
		{
			return _typeName;
		}
		set
		{
			_typeName = value;
		}
	}

	public AssemblyName AssemblyNameText
	{
		get
		{
			return _assemblyName;
		}
		set
		{
			_assemblyName = value;
		}
	}

	public TypeInAssembly(string typeName, AssemblyName assemblyName)
	{
		_typeName = typeName;
		_assemblyName = assemblyName;
	}
}
