using System;
using System.Runtime.Serialization;

namespace Microsoft.Office.Server.Search.Query.Gateway;

[DataContract(Namespace = "http://www.microsoft.com/sharepoint/search/KnownTypes/2008/08")]
public class NumericRefinementInterval : RefinementInterval
{
	[DataMember]
	public long LowerNum { get; set; }

	[DataMember]
	public long UpperNum { get; set; }

	[DataMember]
	public override IComparable Lower
	{
		get
		{
			return LowerNum;
		}
		set
		{
			LowerNum = (long)(object)value;
		}
	}

	[DataMember]
	public override IComparable Upper
	{
		get
		{
			return UpperNum;
		}
		set
		{
			UpperNum = (long)(object)value;
		}
	}

	public NumericRefinementInterval(long lowerNum, long upperNum)
	{
		LowerNum = lowerNum;
		UpperNum = upperNum;
	}

	public override bool Contains(RefinementInterval interval)
	{
		if (interval is NumericRefinementInterval)
		{
			NumericRefinementInterval numericRefinementInterval = interval as NumericRefinementInterval;
			if (LowerNum <= numericRefinementInterval.LowerNum)
			{
				return UpperNum >= numericRefinementInterval.UpperNum;
			}
			return false;
		}
		return false;
	}

	public override object Clone()
	{
		NumericRefinementInterval numericRefinementInterval = new NumericRefinementInterval(LowerNum, UpperNum);
		numericRefinementInterval.CustomValue = base.CustomValue;
		return numericRefinementInterval;
	}

	public override string ToString()
	{
		return $"[{LowerNum},{UpperNum}]";
	}
}
