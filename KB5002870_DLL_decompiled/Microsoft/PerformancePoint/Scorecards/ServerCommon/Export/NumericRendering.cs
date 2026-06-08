using System;
using System.Xml.Serialization;

namespace Microsoft.PerformancePoint.Scorecards.ServerCommon.Export;

[Serializable]
public class NumericRendering : GridDisplayElementRendering
{
	private decimal numericValue;

	private bool isGridDisplayElementVarianceOrScore;

	public decimal NumericValue
	{
		get
		{
			return numericValue;
		}
		set
		{
			numericValue = value;
		}
	}

	[XmlIgnore]
	public bool IsGridDisplayElementVarianceOrScore
	{
		get
		{
			return isGridDisplayElementVarianceOrScore;
		}
		set
		{
			isGridDisplayElementVarianceOrScore = value;
		}
	}

	[XmlIgnore]
	public string DisplayValue
	{
		get
		{
			if (base.Range == null || base.Range.Text == null)
			{
				return null;
			}
			return base.Range.Text;
		}
	}
}
