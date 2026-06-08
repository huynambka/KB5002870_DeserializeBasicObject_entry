using System;

namespace Microsoft.Office.Project.DataEdit.Contours;

[Serializable]
internal class RateValue
{
	public double rateStd;

	public double rateOvt;

	public double costPerUse;

	public RateValue(double rateStd, double rateOvt, double costPerUse)
	{
		this.rateStd = rateStd;
		this.rateOvt = rateOvt;
		this.costPerUse = costPerUse;
	}

	public RateValue()
	{
	}
}
