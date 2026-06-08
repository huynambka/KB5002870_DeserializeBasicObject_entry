using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Xml.Serialization;

namespace Microsoft.PerformancePoint.Scorecards;

[Serializable]
public class GridTargetSettings : ICloneable, IDiffable, IValidate
{
	private bool showValue = true;

	private bool showActualAsTarget;

	private bool ignoreScoreFilter;

	private GridScoreSettings scoreSettings = new GridScoreSettings();

	private GridIndicatorSettings indicatorSettings = new GridIndicatorSettings();

	private GridVarianceSettings varianceSettings;

	private DataValuePosition position = DataValuePosition.NotDisplayed;

	private bool filterEmptyRows;

	private DataValuePosition positionActual = DataValuePosition.NotDisplayed;

	[XmlElement]
	public GridVarianceSettings VarianceSettings
	{
		get
		{
			return varianceSettings;
		}
		set
		{
			varianceSettings = value;
		}
	}

	[XmlElement]
	public bool FilterEmptyRows
	{
		get
		{
			return filterEmptyRows;
		}
		set
		{
			filterEmptyRows = value;
		}
	}

	[XmlElement]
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

	[XmlElement]
	public DataValuePosition PositionActual
	{
		get
		{
			return positionActual;
		}
		set
		{
			positionActual = value;
		}
	}

	[XmlElement]
	public GridScoreSettings ScoreSettings
	{
		get
		{
			return scoreSettings;
		}
		set
		{
			scoreSettings = value;
		}
	}

	[XmlElement]
	public GridIndicatorSettings IndicatorSettings
	{
		get
		{
			return indicatorSettings;
		}
		set
		{
			indicatorSettings = value;
		}
	}

	[XmlIgnore]
	public ReadOnlyCollection<TargetCellElements> CellElements => GenerateTargetCellElementsFromPosition().AsReadOnly();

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
	public bool ShowActualAsTarget
	{
		get
		{
			return showActualAsTarget;
		}
		set
		{
			showActualAsTarget = value;
		}
	}

	[XmlAttribute]
	public bool IgnoreScoreFilter
	{
		get
		{
			return ignoreScoreFilter;
		}
		set
		{
			ignoreScoreFilter = value;
		}
	}

	private void GetElementInPosition(DataValuePosition pos, List<TargetCellElements> elems)
	{
		if (Position == pos)
		{
			elems.Add(TargetCellElements.Target);
		}
		else if (scoreSettings.Position == pos)
		{
			elems.Add(TargetCellElements.Score);
		}
		else if (varianceSettings.Position == pos)
		{
			elems.Add(TargetCellElements.Variance);
		}
		else if (PositionActual == pos)
		{
			elems.Add(TargetCellElements.Actual);
		}
	}

	private List<TargetCellElements> GenerateTargetCellElementsFromPosition()
	{
		List<TargetCellElements> list = new List<TargetCellElements>();
		switch (indicatorSettings.Position)
		{
		case IndicatorPosition.Left:
			list.Add(TargetCellElements.Indicator);
			if (indicatorSettings.ShowText)
			{
				list.Add(TargetCellElements.IndicatorText);
			}
			GetElementInPosition(DataValuePosition.Left, list);
			GetElementInPosition(DataValuePosition.Right, list);
			break;
		case IndicatorPosition.Center:
			GetElementInPosition(DataValuePosition.Left, list);
			list.Add(TargetCellElements.Indicator);
			if (indicatorSettings.ShowText)
			{
				list.Add(TargetCellElements.IndicatorText);
			}
			GetElementInPosition(DataValuePosition.Right, list);
			break;
		case IndicatorPosition.Right:
			GetElementInPosition(DataValuePosition.Left, list);
			GetElementInPosition(DataValuePosition.Right, list);
			list.Add(TargetCellElements.Indicator);
			if (indicatorSettings.ShowText)
			{
				list.Add(TargetCellElements.IndicatorText);
			}
			break;
		case IndicatorPosition.NotDisplayed:
			GetElementInPosition(DataValuePosition.Left, list);
			GetElementInPosition(DataValuePosition.Right, list);
			break;
		default:
			throw new NotImplementedException();
		}
		return list;
	}

	public GridTargetSettings()
	{
		varianceSettings = new GridVarianceSettings();
		scoreSettings = new GridScoreSettings();
		indicatorSettings = new GridIndicatorSettings();
	}

	public GridTargetSettings(GridTargetSettings template)
	{
		if (template == null)
		{
			throw new ArgumentNullException("template");
		}
		varianceSettings = (GridVarianceSettings)template.varianceSettings.Clone();
		showValue = template.showValue;
		showActualAsTarget = template.showActualAsTarget;
		ignoreScoreFilter = template.ignoreScoreFilter;
		indicatorSettings = (GridIndicatorSettings)template.indicatorSettings.Clone();
		scoreSettings = (GridScoreSettings)template.scoreSettings.Clone();
		varianceSettings = (GridVarianceSettings)template.varianceSettings.Clone();
		position = template.position;
		positionActual = template.positionActual;
		filterEmptyRows = template.filterEmptyRows;
	}

	public object Clone()
	{
		return new GridTargetSettings(this);
	}

	public virtual DiffCollection Diff(object oldValue)
	{
		if (!(oldValue is GridTargetSettings gridTargetSettings))
		{
			throw new ArgumentException(ClientResources.GetString("ExpectingObject_TypeGridTargetSettings"), "oldValue");
		}
		DiffCollection diffCollection = new DiffCollection();
		if (ShowValue != gridTargetSettings.ShowValue)
		{
			diffCollection.Add(new Diff(ClientResources.GetString("GridTargetSettings_ShowValue"), gridTargetSettings.ShowValue.ToString(), ShowValue.ToString()));
		}
		if (ShowActualAsTarget != gridTargetSettings.ShowActualAsTarget)
		{
			diffCollection.Add(new Diff(ClientResources.GetString("GridTargetSettings_ShowActualAsTarget"), gridTargetSettings.ShowActualAsTarget.ToString(), ShowActualAsTarget.ToString()));
		}
		if (IgnoreScoreFilter != gridTargetSettings.IgnoreScoreFilter)
		{
			diffCollection.Add(new Diff(ClientResources.GetString("GridTargetSettings_IgnoreScoreFilter"), gridTargetSettings.IgnoreScoreFilter.ToString(), IgnoreScoreFilter.ToString()));
		}
		if (Position != gridTargetSettings.Position)
		{
			diffCollection.Add(new Diff(ClientResources.GetString("GridTargetSettings_Position"), gridTargetSettings.Position.ToString(), Position.ToString()));
		}
		if (PositionActual != gridTargetSettings.PositionActual)
		{
			diffCollection.Add(new Diff(ClientResources.GetString("GridTargetSettings_PositionActual"), gridTargetSettings.PositionActual.ToString(), PositionActual.ToString()));
		}
		if (FilterEmptyRows != gridTargetSettings.FilterEmptyRows)
		{
			diffCollection.Add(new Diff(ClientResources.GetString("GridTargetSettings_FilterEmptyRows"), gridTargetSettings.FilterEmptyRows.ToString(), FilterEmptyRows.ToString()));
		}
		if (VarianceSettings != gridTargetSettings.VarianceSettings)
		{
			DiffCollection diffCollection2 = varianceSettings.Diff(gridTargetSettings.VarianceSettings);
			if (diffCollection2 != null)
			{
				diffCollection.AddRange(diffCollection2);
			}
		}
		if (ScoreSettings != gridTargetSettings.ScoreSettings)
		{
			DiffCollection diffCollection3 = ScoreSettings.Diff(gridTargetSettings.ScoreSettings);
			if (diffCollection3 != null)
			{
				diffCollection.AddRange(diffCollection3);
			}
		}
		if (IndicatorSettings != gridTargetSettings.IndicatorSettings)
		{
			DiffCollection diffCollection4 = IndicatorSettings.Diff(gridTargetSettings.IndicatorSettings);
			if (diffCollection4 != null)
			{
				diffCollection.AddRange(diffCollection4);
			}
		}
		return diffCollection;
	}

	public void Validate()
	{
	}
}
