using System;
using System.Runtime.Serialization;

namespace Microsoft.Office.Server.Search.Query.Gateway;

[DataContract(Namespace = "http://www.microsoft.com/sharepoint/search/KnownTypes/2008/08")]
public class DateRefinementInterval : RefinementInterval
{
	[DataMember]
	public DateTime LowerDate { get; set; }

	[DataMember]
	public DateTime UpperDate { get; set; }

	[DataMember]
	public override IComparable Lower
	{
		get
		{
			return LowerDate;
		}
		set
		{
			LowerDate = (DateTime)(object)value;
		}
	}

	[DataMember]
	public override IComparable Upper
	{
		get
		{
			return UpperDate;
		}
		set
		{
			UpperDate = (DateTime)(object)value;
		}
	}

	public DateRefinementInterval(DateTime lowerDate, DateTime upperDate)
	{
		LowerDate = lowerDate;
		UpperDate = upperDate;
	}

	public override bool Contains(RefinementInterval interval)
	{
		if (interval is DateRefinementInterval)
		{
			DateRefinementInterval dateRefinementInterval = interval as DateRefinementInterval;
			if (LowerDate <= dateRefinementInterval.LowerDate)
			{
				return UpperDate >= dateRefinementInterval.UpperDate;
			}
			return false;
		}
		return false;
	}

	public override object Clone()
	{
		DateRefinementInterval dateRefinementInterval = new DateRefinementInterval(LowerDate, UpperDate);
		dateRefinementInterval.CustomValue = base.CustomValue;
		return dateRefinementInterval;
	}

	public override string ToString()
	{
		return $"[{LowerDate.ToString()},{UpperDate.ToString()}]";
	}
}
