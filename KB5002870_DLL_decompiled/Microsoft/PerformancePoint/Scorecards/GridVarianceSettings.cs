using System;
using System.Globalization;
using System.Xml.Serialization;

namespace Microsoft.PerformancePoint.Scorecards;

[Serializable]
public class GridVarianceSettings : ICloneable, IDiffable, IValidate
{
	private VarianceDisplayType displayType;

	private VarianceType varianceType;

	private DataValuePosition position;

	private int numDecimalPlaces;

	private bool showValue;

	[XmlAttribute]
	public int NumDecimalPlaces
	{
		get
		{
			return numDecimalPlaces;
		}
		set
		{
			numDecimalPlaces = value;
		}
	}

	[XmlAttribute]
	public VarianceType VarianceType
	{
		get
		{
			return varianceType;
		}
		set
		{
			varianceType = value;
		}
	}

	[XmlAttribute]
	public VarianceDisplayType DisplayType
	{
		get
		{
			return displayType;
		}
		set
		{
			displayType = value;
		}
	}

	[XmlAttribute]
	public bool ShowValue
	{
		get
		{
			return showValue;
		}
		set
		{
			showValue = value;
		}
	}

	[XmlAttribute]
	public DataValuePosition Position
	{
		get
		{
			return position;
		}
		set
		{
			position = value;
		}
	}

	public GridVarianceSettings()
	{
		VarianceType = VarianceType.VarianceToTarget;
		DisplayType = VarianceDisplayType.ShowPercent;
		ShowValue = false;
		Position = DataValuePosition.NotDisplayed;
		numDecimalPlaces = 0;
	}

	public GridVarianceSettings(GridVarianceSettings template)
	{
		if (template == null)
		{
			throw new ArgumentNullException("template");
		}
		DisplayType = template.DisplayType;
		ShowValue = template.ShowValue;
		Position = template.Position;
		VarianceType = template.VarianceType;
		numDecimalPlaces = template.numDecimalPlaces;
	}

	public object Clone()
	{
		return new GridVarianceSettings(this);
	}

	public void Validate()
	{
	}

	public virtual DiffCollection Diff(object oldValue)
	{
		if (!(oldValue is GridVarianceSettings gridVarianceSettings))
		{
			throw new ArgumentException(ClientResources.GetString("ExpectingObject_TypeGridVarianceSettings"), "oldValue");
		}
		DiffCollection diffCollection = new DiffCollection();
		if (DisplayType != gridVarianceSettings.DisplayType)
		{
			diffCollection.Add(new Diff(ClientResources.GetString("GridVarianceSettings_DisplayType"), gridVarianceSettings.DisplayType.ToString(), DisplayType.ToString()));
		}
		if (ShowValue != gridVarianceSettings.ShowValue)
		{
			diffCollection.Add(new Diff(ClientResources.GetString("GridVarianceSettings_ShowValue"), gridVarianceSettings.ShowValue.ToString(), ShowValue.ToString()));
		}
		if (Position != gridVarianceSettings.Position)
		{
			diffCollection.Add(new Diff(ClientResources.GetString("GridVarianceSettings_Position"), gridVarianceSettings.Position.ToString(), Position.ToString()));
		}
		if (VarianceType != gridVarianceSettings.VarianceType)
		{
			diffCollection.Add(new Diff(ClientResources.GetString("GridVarianceSettings_VarianceType"), gridVarianceSettings.VarianceType.ToString(), VarianceType.ToString()));
		}
		if (NumDecimalPlaces != gridVarianceSettings.NumDecimalPlaces)
		{
			diffCollection.Add(new Diff(ClientResources.GetString("GridVarianceSettings_NumDecimalPlaces"), gridVarianceSettings.NumDecimalPlaces.ToString(CultureInfo.CurrentCulture), NumDecimalPlaces.ToString(CultureInfo.CurrentCulture)));
		}
		return diffCollection;
	}
}
