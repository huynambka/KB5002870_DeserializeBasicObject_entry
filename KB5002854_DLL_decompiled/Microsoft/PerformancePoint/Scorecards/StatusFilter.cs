using System;
using System.Xml.Serialization;

namespace Microsoft.PerformancePoint.Scorecards;

[Serializable]
public class StatusFilter : IValidate, ICloneable, IDiffable
{
	[XmlAttribute]
	public Guid IndicatorLocationGuid { get; set; }

	[XmlAttribute]
	public int BandIndex { get; set; }

	public DiffCollection Diff(object oldValue)
	{
		if (!(oldValue is StatusFilter statusFilter))
		{
			throw new NotSupportedException();
		}
		DiffCollection diffCollection = new DiffCollection();
		Helper.CheckDiff(diffCollection, ClientResources.GetString("StatusFilter_IndicatorGuid"), IndicatorLocationGuid, statusFilter.IndicatorLocationGuid);
		Helper.CheckDiff(diffCollection, ClientResources.GetString("StatusFilter_Band"), BandIndex, statusFilter.BandIndex);
		return diffCollection;
	}

	public object Clone()
	{
		return new StatusFilter(this);
	}

	public StatusFilter(StatusFilter filter)
	{
		if (filter == null)
		{
			throw new ArgumentException(ClientResources.GetString("Parameter_Null"), ClientResources.GetString("Filter_Name"));
		}
		IndicatorLocationGuid = filter.IndicatorLocationGuid;
		BandIndex = filter.BandIndex;
	}

	public StatusFilter()
	{
	}

	public void Validate()
	{
		if (BandIndex < 0)
		{
			throw new BpmException(ClientResources.GetString("ErrorCode_InvalidStatusFilter"), ErrorCode.InvalidStatusFilterBandIndex);
		}
	}
}
