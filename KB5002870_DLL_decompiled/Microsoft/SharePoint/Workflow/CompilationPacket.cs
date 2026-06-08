using System;
using System.CodeDom.Compiler;
using System.Reflection;

namespace Microsoft.SharePoint.Workflow;

internal class CompilationPacket : MarshalByRefObject
{
	private Assembly _assembly;

	private CompilerErrorCollection _errors;

	private string _assemblyPath;

	public Assembly CompiledAssembly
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

	public CompilerErrorCollection Errors
	{
		get
		{
			return _errors;
		}
		set
		{
			_errors = value;
		}
	}

	public string PathToAssembly
	{
		get
		{
			return _assemblyPath;
		}
		set
		{
			_assemblyPath = value;
		}
	}

	public override object InitializeLifetimeService()
	{
		return null;
	}
}
