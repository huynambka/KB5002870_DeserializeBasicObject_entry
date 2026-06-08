using System.Reflection;

namespace Microsoft.SharePoint.Workflow;

internal class AssemblyLockPair
{
	private Assembly _internalAssembly;

	private Assembly _internalFallbackAssembly;

	private object _lockObj;

	public Assembly CompiledAssembly
	{
		get
		{
			return _internalAssembly;
		}
		set
		{
			_internalAssembly = value;
		}
	}

	public Assembly CompiledFallbackAssembly
	{
		get
		{
			return _internalFallbackAssembly;
		}
		set
		{
			_internalFallbackAssembly = value;
		}
	}

	public int OwnerID { get; set; }

	public object LockObject => _lockObj;

	public AssemblyLockPair()
	{
		_lockObj = new object();
	}
}
