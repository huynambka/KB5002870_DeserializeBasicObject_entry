using System;
using System.Xml.Serialization;

namespace Microsoft.PerformancePoint.Scorecards;

[Serializable]
public class GridIndicatorSettings : ICloneable, IDiffable, IValidate
{
	private bool showBackColor;

	private bool showForeColor;

	private bool showText;

	private bool showImage = true;

	private IndicatorPosition position = IndicatorPosition.Center;

	[XmlAttribute]
	public bool ShowImage
	{
		get
		{
			return showImage;
		}
		set
		{
			showImage = value;
		}
	}

	[XmlAttribute]
	public bool ShowText
	{
		get
		{
			return showText;
		}
		set
		{
			showText = value;
		}
	}

	[XmlAttribute]
	public bool ShowForeColor
	{
		get
		{
			return showForeColor;
		}
		set
		{
			showForeColor = value;
		}
	}

	[XmlAttribute]
	public bool ShowBackColor
	{
		get
		{
			return showBackColor;
		}
		set
		{
			showBackColor = value;
		}
	}

	public IndicatorPosition Position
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

	public GridIndicatorSettings()
	{
	}

	public GridIndicatorSettings(GridIndicatorSettings template)
	{
		if (template == null)
		{
			throw new ArgumentNullException("template");
		}
		position = template.position;
		showBackColor = template.showBackColor;
		showForeColor = template.showForeColor;
		showImage = template.showImage;
		showText = template.showText;
	}

	public object Clone()
	{
		return new GridIndicatorSettings(this);
	}

	public void Validate()
	{
	}

	public virtual DiffCollection Diff(object oldValue)
	{
		if (!(oldValue is GridIndicatorSettings gridIndicatorSettings))
		{
			throw new ArgumentException(ClientResources.GetString("ExpectingObject_TypeGridIndicatorSettings"), "oldValue");
		}
		DiffCollection diffCollection = new DiffCollection();
		if (Position != gridIndicatorSettings.Position)
		{
			diffCollection.Add(new Diff(ClientResources.GetString("GridIndicatorSettings_Position"), gridIndicatorSettings.Position.ToString(), Position.ToString()));
		}
		if (ShowBackColor != gridIndicatorSettings.ShowBackColor)
		{
			diffCollection.Add(new Diff(ClientResources.GetString("GridIndicatorSettings_ShowBackColor"), gridIndicatorSettings.ShowBackColor.ToString(), ShowBackColor.ToString()));
		}
		if (ShowForeColor != gridIndicatorSettings.ShowForeColor)
		{
			diffCollection.Add(new Diff(ClientResources.GetString("GridIndicatorSettings_ShowForeColor"), gridIndicatorSettings.ShowForeColor.ToString(), ShowForeColor.ToString()));
		}
		if (ShowImage != gridIndicatorSettings.ShowImage)
		{
			diffCollection.Add(new Diff(ClientResources.GetString("GridIndicatorSettings_ShowImage"), gridIndicatorSettings.ShowImage.ToString(), ShowImage.ToString()));
		}
		if (ShowText != gridIndicatorSettings.ShowText)
		{
			diffCollection.Add(new Diff(ClientResources.GetString("GridIndicatorSettings_ShowText"), gridIndicatorSettings.ShowText.ToString(), ShowText.ToString()));
		}
		return diffCollection;
	}
}
