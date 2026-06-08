using System;
using System.Xml.Serialization;

namespace Microsoft.PerformancePoint.Scorecards;

[Serializable]
[XmlInclude(typeof(GridDisplayElementActual))]
[XmlInclude(typeof(GridDisplayElementAggregation))]
[XmlInclude(typeof(GridDisplayElementHyperLink))]
[XmlInclude(typeof(GridDisplayElementIndicator))]
[XmlInclude(typeof(GridDisplayElementIndicatorText))]
[XmlInclude(typeof(GridDisplayElementScore))]
[XmlInclude(typeof(GridDisplayElementTarget))]
[XmlInclude(typeof(GridDisplayElementText))]
[XmlInclude(typeof(GridDisplayElementVariance))]
public abstract class GridDisplayElement
{
	private string text;

	private string tooltipText = string.Empty;

	private GridCellElmentStatus status;

	[XmlElement]
	public string Text
	{
		get
		{
			return text;
		}
		set
		{
			text = value;
		}
	}

	[XmlElement]
	public string TooltipText
	{
		get
		{
			return tooltipText;
		}
		set
		{
			tooltipText = value;
		}
	}

	[XmlAttribute]
	public GridCellElmentStatus Status
	{
		get
		{
			return status;
		}
		set
		{
			status = value;
		}
	}

	protected GridDisplayElement()
	{
	}

	protected GridDisplayElement(GridDisplayElement template)
	{
		if (template != null)
		{
			text = template.text;
			tooltipText = template.tooltipText;
		}
	}

	public static GridDisplayElement CreateIndicatorImageElement(RepositoryLocation indicatorLocation, int indicatorBand, string tooltipText)
	{
		return CreateIndicatorImageElement(indicatorLocation, indicatorBand, tooltipText, GridCellElmentStatus.OK);
	}

	public static GridDisplayElement CreateIndicatorImageElement(RepositoryLocation indicatorLocation, int indicatorBand, string tooltipText, GridCellElmentStatus status)
	{
		GridDisplayElementIndicator gridDisplayElementIndicator = new GridDisplayElementIndicator();
		gridDisplayElementIndicator.IndicatorLocation = indicatorLocation;
		gridDisplayElementIndicator.IndicatorBand = indicatorBand;
		gridDisplayElementIndicator.Text = tooltipText;
		gridDisplayElementIndicator.TooltipText = tooltipText;
		gridDisplayElementIndicator.Status = status;
		return gridDisplayElementIndicator;
	}

	public static GridDisplayElement CreateLinkElement(string text, string linkUrl)
	{
		GridDisplayElementHyperLink gridDisplayElementHyperLink = new GridDisplayElementHyperLink();
		gridDisplayElementHyperLink.Text = text;
		gridDisplayElementHyperLink.LinkUrl = linkUrl;
		return gridDisplayElementHyperLink;
	}

	public static GridDisplayElementText CreateErrorTextElement(string errorText)
	{
		GridDisplayElementText gridDisplayElementText = new GridDisplayElementText();
		gridDisplayElementText.Text = errorText;
		gridDisplayElementText.TooltipText = string.Empty;
		gridDisplayElementText.Status = GridCellElmentStatus.InError;
		return gridDisplayElementText;
	}

	public static GridDisplayElement CreateEmptyElement(string empty)
	{
		GridDisplayElementText gridDisplayElementText = new GridDisplayElementText();
		gridDisplayElementText.Text = string.Empty;
		gridDisplayElementText.TooltipText = string.Empty;
		gridDisplayElementText.Status = GridCellElmentStatus.OK;
		return gridDisplayElementText;
	}
}
