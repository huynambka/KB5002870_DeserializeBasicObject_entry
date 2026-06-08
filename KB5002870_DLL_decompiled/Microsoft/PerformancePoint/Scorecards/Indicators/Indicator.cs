using System;
using System.Collections.Generic;
using System.Globalization;
using System.Xml.Serialization;

namespace Microsoft.PerformancePoint.Scorecards.Indicators;

[Serializable]
public class Indicator : FirstClassElement, ICloneable, IDiffable, IEquatable<Indicator>
{
	private IndicatorType indicatorType;

	private IndicatorBandCollection indicatorBands = new IndicatorBandCollection();

	private IndicatorBand noDataIndicatorBand = new IndicatorBand();

	private bool builtIn;

	[XmlIgnore]
	public int NumberOfBands => indicatorBands.Count;

	[XmlAttribute]
	public IndicatorType IndicatorType
	{
		get
		{
			return indicatorType;
		}
		set
		{
			indicatorType = value;
		}
	}

	[XmlAttribute]
	public bool IsBuiltIn
	{
		get
		{
			return builtIn;
		}
		set
		{
			builtIn = value;
		}
	}

	[XmlElement]
	public IndicatorBand NoDataIndicatorBand
	{
		get
		{
			return noDataIndicatorBand;
		}
		set
		{
			noDataIndicatorBand = value;
		}
	}

	[XmlArray]
	public IndicatorBandCollection IndicatorBands => indicatorBands;

	public Indicator()
	{
		base.ContentType = FCOContentType.PpsIndicator;
	}

	public override List<RepositoryLocation> GetChildFCOLocations()
	{
		return new List<RepositoryLocation>();
	}

	public string GetIndicatorBandName(int index)
	{
		if (index > indicatorBands.Count - 1)
		{
			return "";
		}
		if (indicatorType == IndicatorType.Standard)
		{
			if (index == 0)
			{
				return string.Format(CultureInfo.CurrentCulture, ClientResources.GetString("Indicator_Level_Standard_Worst"), new object[1] { index + 1 });
			}
			if (index == indicatorBands.Count - 1)
			{
				return string.Format(CultureInfo.CurrentCulture, ClientResources.GetString("Indicator_Level_Standard_Best"), new object[1] { index + 1 });
			}
			return string.Format(CultureInfo.CurrentCulture, ClientResources.GetString("Indicator_Level_Standard"), new object[1] { index + 1 });
		}
		string format = ClientResources.GetString("Indicator_Level_Centered_Under_Worst");
		string format2 = ClientResources.GetString("Indicator_Level_Centered_Under_Best");
		string format3 = ClientResources.GetString("Indicator_Level_Centered_Under");
		if (index >= indicatorBands.Count / 2)
		{
			format = ClientResources.GetString("Indicator_Level_Centered_Over_Worst");
			format2 = ClientResources.GetString("Indicator_Level_Centered_Over_Best");
			format3 = ClientResources.GetString("Indicator_Level_Centered_Over");
			index = indicatorBands.Count - 1 - index;
		}
		if (index == 0)
		{
			return string.Format(CultureInfo.CurrentCulture, format, new object[1] { index + 1 });
		}
		if (index + 1 == indicatorBands.Count / 2)
		{
			return string.Format(CultureInfo.CurrentCulture, format2, new object[1] { index + 1 });
		}
		return string.Format(CultureInfo.CurrentCulture, format3, new object[1] { index + 1 });
	}

	public override object Clone()
	{
		Indicator indicator = new Indicator();
		indicator.CopyFrom(this);
		return indicator;
	}

	public override void CopyFrom(Element element)
	{
		base.CopyFrom(element);
		if (element is Indicator indicator)
		{
			indicatorType = indicator.indicatorType;
			builtIn = indicator.builtIn;
			noDataIndicatorBand = (IndicatorBand)indicator.noDataIndicatorBand.Clone();
			indicatorBands = (IndicatorBandCollection)indicator.indicatorBands.Clone();
		}
	}

	public override void Validate()
	{
		base.Validate();
		if ((IndicatorType == IndicatorType.Centered && NumberOfBands < Constants.MinCenteredIndicatorNumberOfBands) || (IndicatorType == IndicatorType.Centered && NumberOfBands > Constants.MaxCenteredIndicatorNumberOfBands) || (IndicatorType == IndicatorType.Standard && NumberOfBands < Constants.MinStandardIndicatorNumberOfBands) || (IndicatorType == IndicatorType.Standard && NumberOfBands > Constants.MaxStandardIndicatorNumberOfBands) || (IndicatorType == IndicatorType.Centered && NumberOfBands % 2 != 0))
		{
			string msg = string.Format(CultureInfo.CurrentCulture, ClientResources.GetString("ErrorCode_InvalidIndicator"), new object[3]
			{
				"NumberOfBands",
				GetType(),
				Guid
			});
			throw new BpmException(msg, ErrorCode.InvalidIndicator);
		}
		noDataIndicatorBand.Validate();
		IndicatorBands.Validate();
	}

	public override DiffCollection Diff(object oldValue)
	{
		if (oldValue == null)
		{
			return new DiffCollection();
		}
		if (!(oldValue is Indicator))
		{
			throw new NotSupportedException();
		}
		DiffCollection diffCollection = base.Diff(oldValue);
		IndicatorBand oldValue2 = ((Indicator)oldValue).NoDataIndicatorBand;
		DiffCollection diffCollection2 = NoDataIndicatorBand.Diff(oldValue2);
		if (diffCollection2.Count > 0)
		{
			diffCollection.Add(new Diff(string.Format(CultureInfo.CurrentCulture, ClientResources.GetString("IndicatorBandCollection_FieldChangedFormat"), new object[1] { NoDataIndicatorBand.ToolTip }), ClientResources.GetString("IndicatorBandCollection_FieldChangedValue"), ClientResources.GetString("IndicatorBandCollection_FieldChangedValue")));
		}
		DiffIndicatorBands(diffCollection, oldValue);
		return diffCollection;
	}

	private void DiffIndicatorBands(DiffCollection diffs, object oldValue)
	{
		int count = IndicatorBands.Count;
		int count2 = ((Indicator)oldValue).indicatorBands.Count;
		int num = ((count > count2) ? count2 : count);
		for (int i = 0; i < num; i++)
		{
			IndicatorBand indicatorBand = IndicatorBands[i];
			DiffCollection diffCollection = indicatorBand.Diff(((Indicator)oldValue).indicatorBands[i]);
			if (diffCollection.Count > 0)
			{
				diffs.AddRange(diffCollection);
			}
		}
		if (count > num)
		{
			for (int j = count - num; j < count; j++)
			{
				IndicatorBand indicatorBand2 = IndicatorBands[j];
				if (indicatorBand2 != null)
				{
					diffs.Add(new Diff(string.Format(CultureInfo.CurrentCulture, ClientResources.GetString("IndicatorBandCollection_FieldChangedFormat"), new object[1] { indicatorBand2.ToolTip }), ClientResources.GetString("IndicatorBandCollection_FieldChangedValue"), ClientResources.GetString("OldValueMissing")));
				}
			}
		}
		else
		{
			if (count2 <= num)
			{
				return;
			}
			for (int k = count2 - num; k < count2; k++)
			{
				IndicatorBand indicatorBand3 = ((Indicator)oldValue).indicatorBands[k];
				if (indicatorBand3 != null)
				{
					diffs.Add(new Diff(string.Format(CultureInfo.CurrentCulture, ClientResources.GetString("IndicatorBandCollection_FieldChangedFormat"), new object[1] { indicatorBand3.ToolTip }), ClientResources.GetString("OldValueMissing"), ClientResources.GetString("IndicatorBandCollection_FieldChangedValue")));
				}
			}
		}
	}

	public bool Equals(Indicator other)
	{
		if (other != null)
		{
			return Equals((FirstClassElement)other);
		}
		return false;
	}
}
