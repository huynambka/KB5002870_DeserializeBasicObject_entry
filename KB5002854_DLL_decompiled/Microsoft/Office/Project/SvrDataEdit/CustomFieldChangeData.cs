using System;
using Microsoft.Office.Project.Server.Library;

namespace Microsoft.Office.Project.SvrDataEdit;

internal struct CustomFieldChangeData
{
	private Guid pid;

	private string cfName;

	private CustomField.LocalType cfType;

	private object value;

	internal Guid Pid
	{
		get
		{
			return pid;
		}
		set
		{
			pid = value;
		}
	}

	internal object Value
	{
		get
		{
			return value;
		}
		set
		{
			this.value = value;
		}
	}

	internal string CFName
	{
		get
		{
			return cfName;
		}
		set
		{
			cfName = value;
		}
	}

	internal CustomField.LocalType CFType
	{
		get
		{
			return cfType;
		}
		set
		{
			cfType = value;
		}
	}

	internal CustomFieldChangeData(Guid pid, object value, string cfName, CustomField.LocalType cfType)
	{
		this.pid = pid;
		this.value = value;
		this.cfName = cfName;
		this.cfType = cfType;
	}

	public override string ToString()
	{
		return cfName + ", " + ((value == null) ? "null" : value.ToString());
	}

	public override bool Equals(object obj)
	{
		CustomFieldChangeData? customFieldChangeData = obj as CustomFieldChangeData?;
		if (!customFieldChangeData.HasValue)
		{
			return false;
		}
		if (CFName == customFieldChangeData.Value.CFName && CFType == customFieldChangeData.Value.CFType && Pid == customFieldChangeData.Value.Pid)
		{
			return object.Equals(Value, customFieldChangeData.Value.Value);
		}
		return false;
	}

	public override int GetHashCode()
	{
		return base.GetHashCode();
	}
}
