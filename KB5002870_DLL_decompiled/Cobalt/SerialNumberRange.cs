using System;
using Cobalt.Base;

namespace Cobalt;

[Serializable]
public class SerialNumberRange
{
	private readonly ArrayGuid _guid;

	private readonly RangeSet _rangeSet;

	public ArrayGuid Guid => _guid;

	public RangeSet RangeSet => _rangeSet;

	public bool IsSingleSerialNumber => _rangeSet.IsSingleValue;

	public SerialNumber SingleSerialNumber
	{
		get
		{
			if (!IsSingleSerialNumber)
			{
				throw new ArgumentException("SingleSerialNumber only valid when IsSingleSerialNumber == true");
			}
			return new SerialNumber(_guid, _rangeSet.SingleValue);
		}
	}

	public SerialNumberRange(ArrayGuid guid, RangeSet rangeSet)
	{
		if (guid.IsEmpty || rangeSet.IsNil)
		{
			throw new ArgumentException("Guid and/or sequentialRange in SerialNumberRange must not be Nil");
		}
		_guid = guid;
		_rangeSet = rangeSet;
	}

	public override string ToString()
	{
		return "(" + _guid.ToString() + ", {" + _rangeSet.ToString() + "})";
	}
}
