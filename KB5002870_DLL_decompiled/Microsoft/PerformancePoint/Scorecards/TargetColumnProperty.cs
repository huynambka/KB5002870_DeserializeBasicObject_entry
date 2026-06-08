using System;
using System.Globalization;
using System.Xml.Serialization;

namespace Microsoft.PerformancePoint.Scorecards;

[Serializable]
internal class TargetColumnProperty : ColumnProperty, ICloneable, IDiffable
{
	private bool showRollUp = true;

	private bool showImage = true;

	private bool showText;

	private bool showBackColor;

	private bool showForeColor;

	private bool showScore;

	private bool showValue = true;

	private bool showActualAsTarget;

	private bool ignoreScoreFilter;

	[XmlAttribute]
	public bool ShowRollUp
	{
		get
		{
			return showRollUp;
		}
		set
		{
			showRollUp = value;
		}
	}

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
	public bool ShowScore
	{
		get
		{
			return showScore;
		}
		set
		{
			showScore = value;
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

	public override object Clone()
	{
		TargetColumnProperty targetColumnProperty = new TargetColumnProperty();
		targetColumnProperty.CopyFrom(this);
		return targetColumnProperty;
	}

	public virtual void CopyFrom(TargetColumnProperty columnProperty)
	{
		base.CopyFrom(columnProperty);
		showRollUp = columnProperty.showRollUp;
		showImage = columnProperty.showImage;
		showText = columnProperty.showText;
		showBackColor = columnProperty.showBackColor;
		showForeColor = columnProperty.showForeColor;
		showScore = columnProperty.showScore;
		showValue = columnProperty.showValue;
		showActualAsTarget = columnProperty.showActualAsTarget;
		ignoreScoreFilter = columnProperty.ignoreScoreFilter;
	}

	public override DiffCollection Diff(object oldValue)
	{
		if (!(oldValue is TargetColumnProperty targetColumnProperty))
		{
			throw new NotSupportedException();
		}
		DiffCollection diffCollection = base.Diff(targetColumnProperty);
		string format = Helper.GetString("ColumnProperty_ForProperty", Helper.GetCurrentUICulture());
		if (targetColumnProperty.showRollUp != showRollUp)
		{
			diffCollection.Add(new Diff(string.Format(CultureInfo.CurrentCulture, format, new object[2]
			{
				base.ColumnDisplayName,
				Helper.GetString("ColumnProperty_ShowRollUp", Helper.GetCurrentUICulture())
			}), Helper.BoolToString(targetColumnProperty.showRollUp), Helper.BoolToString(showRollUp)));
		}
		if (targetColumnProperty.showImage != showImage)
		{
			diffCollection.Add(new Diff(string.Format(CultureInfo.CurrentCulture, format, new object[2]
			{
				base.ColumnDisplayName,
				Helper.GetString("ColumnProperty_ShowImage", Helper.GetCurrentUICulture())
			}), Helper.BoolToString(targetColumnProperty.showImage), Helper.BoolToString(showImage)));
		}
		if (targetColumnProperty.showText != showText)
		{
			diffCollection.Add(new Diff(string.Format(CultureInfo.CurrentCulture, format, new object[2]
			{
				base.ColumnDisplayName,
				Helper.GetString("ColumnProperty_ShowText", Helper.GetCurrentUICulture())
			}), Helper.BoolToString(targetColumnProperty.showText), Helper.BoolToString(showText)));
		}
		if (targetColumnProperty.showBackColor != showBackColor)
		{
			diffCollection.Add(new Diff(string.Format(CultureInfo.CurrentCulture, format, new object[2]
			{
				base.ColumnDisplayName,
				Helper.GetString("ColumnProperty_ShowBackColor", Helper.GetCurrentUICulture())
			}), Helper.BoolToString(targetColumnProperty.showBackColor), Helper.BoolToString(showBackColor)));
		}
		if (targetColumnProperty.showForeColor != showForeColor)
		{
			diffCollection.Add(new Diff(string.Format(CultureInfo.CurrentCulture, format, new object[2]
			{
				base.ColumnDisplayName,
				Helper.GetString("ColumnProperty_ShowForeColor", Helper.GetCurrentUICulture())
			}), Helper.BoolToString(targetColumnProperty.showForeColor), Helper.BoolToString(showForeColor)));
		}
		if (targetColumnProperty.showScore != showScore)
		{
			diffCollection.Add(new Diff(string.Format(CultureInfo.CurrentCulture, format, new object[2]
			{
				base.ColumnDisplayName,
				Helper.GetString("ColumnProperty_ShowScore", Helper.GetCurrentUICulture())
			}), Helper.BoolToString(targetColumnProperty.showScore), Helper.BoolToString(showScore)));
		}
		if (targetColumnProperty.showValue != showValue)
		{
			diffCollection.Add(new Diff(string.Format(CultureInfo.CurrentCulture, format, new object[2]
			{
				base.ColumnDisplayName,
				Helper.GetString("ColumnProperty_ShowValue", Helper.GetCurrentUICulture())
			}), Helper.BoolToString(targetColumnProperty.showValue), Helper.BoolToString(showValue)));
		}
		if (targetColumnProperty.showActualAsTarget != showActualAsTarget)
		{
			diffCollection.Add(new Diff(string.Format(CultureInfo.CurrentCulture, format, new object[2]
			{
				base.ColumnDisplayName,
				Helper.GetString("ColumnProperty_ShowActualAsTarget", Helper.GetCurrentUICulture())
			}), Helper.BoolToString(targetColumnProperty.showActualAsTarget), Helper.BoolToString(showActualAsTarget)));
		}
		if (targetColumnProperty.ignoreScoreFilter != ignoreScoreFilter)
		{
			diffCollection.Add(new Diff(string.Format(CultureInfo.CurrentCulture, format, new object[2]
			{
				base.ColumnDisplayName,
				Helper.GetString("ColumnProperty_IgnoreScoreFilter", Helper.GetCurrentUICulture())
			}), Helper.BoolToString(targetColumnProperty.ignoreScoreFilter), Helper.BoolToString(ignoreScoreFilter)));
		}
		return diffCollection;
	}
}
