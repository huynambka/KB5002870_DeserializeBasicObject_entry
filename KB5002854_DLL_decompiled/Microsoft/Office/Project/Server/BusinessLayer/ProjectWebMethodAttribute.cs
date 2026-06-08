using System;

namespace Microsoft.Office.Project.Server.BusinessLayer;

internal abstract class ProjectWebMethodAttribute : Attribute
{
	private string _description;

	private string[] _securityPermissions;

	private string[] _inProcPermissions;

	private bool _anyPermissionAllows;

	private string _externalMethodName;

	private bool _isReadOnlySafeMethod;

	public string ExternalMethodName
	{
		get
		{
			return _externalMethodName;
		}
		set
		{
			_externalMethodName = value;
		}
	}

	public string Description
	{
		get
		{
			return _description;
		}
		set
		{
			_description = value;
		}
	}

	public bool AnyPermissionAllows
	{
		get
		{
			return _anyPermissionAllows;
		}
		set
		{
			_anyPermissionAllows = value;
		}
	}

	public string[] SecurityPermissions
	{
		get
		{
			return _securityPermissions;
		}
		set
		{
			_securityPermissions = value;
		}
	}

	public string[] InProcPermissions
	{
		get
		{
			return _inProcPermissions;
		}
		set
		{
			_inProcPermissions = value;
		}
	}

	public bool IsReadOnlySafeMethod
	{
		get
		{
			return _isReadOnlySafeMethod;
		}
		set
		{
			_isReadOnlySafeMethod = value;
		}
	}

	public ProjectWebMethodAttribute()
		: this(string.Empty, false)
	{
	}

	public ProjectWebMethodAttribute(string Description)
		: this(Description, false)
	{
	}

	public ProjectWebMethodAttribute(string Description, string SecurityPermission)
		: this(Description, false, SecurityPermission)
	{
	}

	public ProjectWebMethodAttribute(string Description, bool AnyPermissionAllows, params string[] SecurityPermissions)
	{
		_description = Description;
		_anyPermissionAllows = AnyPermissionAllows;
		_securityPermissions = SecurityPermissions;
		_inProcPermissions = new string[0];
	}
}
