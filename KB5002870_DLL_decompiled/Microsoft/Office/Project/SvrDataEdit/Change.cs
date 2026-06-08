using System.Globalization;

namespace Microsoft.Office.Project.SvrDataEdit;

internal struct Change
{
	private uint pid;

	private object value;

	private object previousValue;

	public uint Pid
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

	public object PreviousValue
	{
		get
		{
			return previousValue;
		}
		set
		{
			previousValue = value;
		}
	}

	public object Value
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

	public Change(uint pid, object value, object previousValue)
	{
		this.pid = pid;
		this.value = value;
		this.previousValue = previousValue;
	}

	public override string ToString()
	{
		return "[" + pid.ToString(CultureInfo.InvariantCulture) + ", " + value.ToString() + ", " + ((previousValue == null) ? "" : previousValue.ToString()) + "]";
	}

	public bool Equals(Change other)
	{
		if (Pid == other.Pid && object.Equals(Value, other.Value))
		{
			return object.Equals(PreviousValue, other.PreviousValue);
		}
		return false;
	}
}
