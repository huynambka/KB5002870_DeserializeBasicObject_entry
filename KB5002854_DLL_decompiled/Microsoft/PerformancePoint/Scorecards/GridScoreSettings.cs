using System;
using System.Xml.Serialization;

namespace Microsoft.PerformancePoint.Scorecards;

[Serializable]
public class GridScoreSettings : ICloneable, IDiffable, IValidate
{
	private bool showValue;

	private ScoreTypes scoreType;

	private RollupTypes rollupType;

	private DataValuePosition position = DataValuePosition.NotDisplayed;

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
	public ScoreTypes ScoreType
	{
		get
		{
			return scoreType;
		}
		set
		{
			scoreType = value;
		}
	}

	[XmlAttribute]
	public RollupTypes RollupType
	{
		get
		{
			return rollupType;
		}
		set
		{
			rollupType = value;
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

	public GridScoreSettings()
	{
		rollupType = RollupTypes.AverageWeighted;
	}

	public GridScoreSettings(GridScoreSettings template)
	{
		if (template == null)
		{
			throw new ArgumentNullException("template");
		}
		showValue = template.showValue;
		scoreType = template.scoreType;
		rollupType = template.rollupType;
		position = template.position;
	}

	public object Clone()
	{
		return new GridScoreSettings(this);
	}

	public virtual DiffCollection Diff(object oldValue)
	{
		if (!(oldValue is GridScoreSettings gridScoreSettings))
		{
			throw new ArgumentException(ClientResources.GetString("ExpectingObject_TypeGridScoreSettings"), "oldValue");
		}
		DiffCollection diffCollection = new DiffCollection();
		if (Position != gridScoreSettings.Position)
		{
			diffCollection.Add(new Diff(ClientResources.GetString("GridScoreSettings_Position"), gridScoreSettings.Position.ToString(), Position.ToString()));
		}
		if (RollupType != gridScoreSettings.RollupType)
		{
			diffCollection.Add(new Diff(ClientResources.GetString("GridScoreSettings_RollupType"), gridScoreSettings.RollupType.ToString(), RollupType.ToString()));
		}
		if (ScoreType != gridScoreSettings.ScoreType)
		{
			diffCollection.Add(new Diff(ClientResources.GetString("GridScoreSettings_ScoreType"), gridScoreSettings.ScoreType.ToString(), ScoreType.ToString()));
		}
		if (ShowValue != gridScoreSettings.ShowValue)
		{
			diffCollection.Add(new Diff(ClientResources.GetString("GridScoreSettings_ShowValue"), gridScoreSettings.ShowValue.ToString(), ShowValue.ToString()));
		}
		return diffCollection;
	}

	public void Validate()
	{
	}
}
