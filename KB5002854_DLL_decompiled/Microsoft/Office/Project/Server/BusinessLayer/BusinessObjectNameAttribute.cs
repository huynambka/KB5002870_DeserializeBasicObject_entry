using System;

namespace Microsoft.Office.Project.Server.BusinessLayer;

internal sealed class BusinessObjectNameAttribute : Attribute
{
	private string _objectname;

	private string _methodname;

	public string ObjectName
	{
		get
		{
			return _objectname;
		}
		set
		{
			_objectname = value;
		}
	}

	public string MethodName
	{
		get
		{
			return _methodname;
		}
		set
		{
			_methodname = value;
		}
	}

	public BusinessObjectNameAttribute(string objectname)
	{
		_objectname = objectname;
		_methodname = string.Empty;
	}

	public BusinessObjectNameAttribute(string objectname, string methodname)
	{
		_objectname = objectname;
		_methodname = methodname;
	}
}
