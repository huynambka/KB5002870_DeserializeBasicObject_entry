using System;

namespace Microsoft.Office.Project.SvrDataEdit;

internal struct PeriodData
{
	private DateTime start;

	private DateTime end;

	private object value;

	public DateTime Start
	{
		get
		{
			return start;
		}
		set
		{
			start = value;
		}
	}

	public DateTime End
	{
		get
		{
			return end;
		}
		set
		{
			end = value;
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

	public PeriodData(DateTime start, DateTime end, object value)
	{
		this.start = start;
		this.end = end;
		this.value = value;
	}

	public override string ToString()
	{
		return "Start = " + start.ToString() + ", End = " + end.ToString() + ", Value = " + value.ToString();
	}

	public override bool Equals(object obj)
	{
		PeriodData? periodData = obj as PeriodData?;
		if (!periodData.HasValue)
		{
			return false;
		}
		if (Start == periodData.Value.Start && End == periodData.Value.End)
		{
			return object.Equals(Value, periodData.Value.Value);
		}
		return false;
	}

	public override int GetHashCode()
	{
		return base.GetHashCode();
	}
}
