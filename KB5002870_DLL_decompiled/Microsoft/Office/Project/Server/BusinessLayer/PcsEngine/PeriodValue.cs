using System.Runtime.Serialization;

namespace Microsoft.Office.Project.Server.BusinessLayer.PcsEngine;

[DataContract]
public class PeriodValue : BaseValue
{
	[DataMember]
	public PeriodData data { get; internal set; }

	public override bool Simple => false;

	public PeriodValue(long dtStart, long dtFinish, double dblValue)
		: this(new PeriodData(dtStart, dtFinish, dblValue))
	{
	}

	public PeriodValue(PeriodData periodData)
	{
		data = periodData;
	}
}
