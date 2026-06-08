using System;

namespace Microsoft.Office.Project.DataEdit.Util;

internal struct TimephasedValue
{
	public DateTime dtStart;

	public DateTime dtFinish;

	public double value;

	public void Init(DateTime _dtStart, DateTime _dtFinish, double _value)
	{
		dtStart = _dtStart;
		dtFinish = _dtFinish;
		value = _value;
	}
}
