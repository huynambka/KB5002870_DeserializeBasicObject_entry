using System.Runtime.Serialization;

namespace Microsoft.Office.Project.Server.BusinessLayer.PcsEngine;

[DataContract]
public class PeriodData
{
	[DataMember]
	public long Start { get; internal set; }

	[DataMember]
	public long Finish { get; internal set; }

	[DataMember]
	public double Value { get; internal set; }

	public PeriodData(long dtStart, long dtFinish, double dblValue)
	{
		Start = dtStart;
		Finish = dtFinish;
		Value = dblValue;
	}
}
