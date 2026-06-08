using System.Runtime.InteropServices;
using System.Security;
using System.Security.Principal;

namespace Microsoft.Ceres.Common.Tools.Sandbox;

public class SandBoxedProcessArguments
{
	private string _userName;

	private string _domain;

	private string _exeName;

	private string _exeCommandLine;

	private string _tempFolderPath;

	private SecureString _password;

	private bool _allowIIS;

	private EnvironmentArg[] _environmentArgs;

	private int _maxChildProcesses;

	private SecurityIdentifier _enabledUserSid;

	private SecurityIdentifier _uniqueSidToAllow;

	public string TempFolderPath
	{
		get
		{
			return _tempFolderPath;
		}
		set
		{
			_tempFolderPath = value;
		}
	}

	public SecurityIdentifier UniqueSidToAllow
	{
		get
		{
			return _uniqueSidToAllow;
		}
		set
		{
			_uniqueSidToAllow = value;
		}
	}

	public SecurityIdentifier EnabledUserSid
	{
		get
		{
			return _enabledUserSid;
		}
		set
		{
			_enabledUserSid = value;
		}
	}

	public int MaxChildProcesses
	{
		get
		{
			return _maxChildProcesses;
		}
		set
		{
			_maxChildProcesses = value;
		}
	}

	public EnvironmentArg[] EnvironmentArgs
	{
		get
		{
			return _environmentArgs;
		}
		set
		{
			_environmentArgs = value;
		}
	}

	public bool AllowIIS
	{
		[return: MarshalAs(UnmanagedType.U1)]
		get
		{
			return _allowIIS;
		}
		[param: MarshalAs(UnmanagedType.U1)]
		set
		{
			_allowIIS = value;
		}
	}

	public string ExeCommandLine
	{
		get
		{
			return _exeCommandLine;
		}
		set
		{
			_exeCommandLine = value;
		}
	}

	public string ExeName
	{
		get
		{
			return _exeName;
		}
		set
		{
			_exeName = value;
		}
	}

	public SecureString Password
	{
		get
		{
			return _password;
		}
		set
		{
			_password = value;
		}
	}

	public string Domain
	{
		get
		{
			return _domain;
		}
		set
		{
			_domain = value;
		}
	}

	public string UserName
	{
		get
		{
			return _userName;
		}
		set
		{
			_userName = value;
		}
	}
}
