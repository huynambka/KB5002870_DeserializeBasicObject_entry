using System;

namespace Microsoft.Office.Project.Server.BusinessLayer;

internal class EmptyValueTimephasedData : ITimephasedIntervalData
{
	private DateTime date;

	public DateTime Date => date;

	public double Value => 0.0;

	internal EmptyValueTimephasedData(DateTime date)
	{
		this.date = date;
	}
}
