using System;
using System.Globalization;
using System.Xml.Serialization;

namespace Microsoft.PerformancePoint.Scorecards;

[Serializable]
public class ToolbarOptions : ICloneable, IDiffable
{
	private bool showToolbar;

	private bool showStatusFilter = true;

	private bool showToolTips = true;

	private bool showExpand = true;

	private bool showCollapse = true;

	private bool showMode = true;

	private bool showToolbarItemsLabel;

	private bool showDefaultRollup = true;

	private bool showWorstChildRollup = true;

	private bool showIndicatorCount = true;

	private bool showInlineText = true;

	[XmlAttribute]
	public bool ShowInlineText
	{
		get
		{
			return showInlineText;
		}
		set
		{
			showInlineText = value;
		}
	}

	[XmlAttribute]
	public bool ShowToolbar
	{
		get
		{
			return showToolbar;
		}
		set
		{
			showToolbar = value;
		}
	}

	[XmlAttribute]
	public bool ShowStatusFilter
	{
		get
		{
			return showStatusFilter;
		}
		set
		{
			showStatusFilter = value;
		}
	}

	[XmlAttribute]
	public bool ShowToolTips
	{
		get
		{
			return showToolTips;
		}
		set
		{
			showToolTips = value;
		}
	}

	[XmlAttribute]
	public bool ShowCollapse
	{
		get
		{
			return showCollapse;
		}
		set
		{
			showCollapse = value;
		}
	}

	[XmlAttribute]
	public bool ShowMode
	{
		get
		{
			return showMode;
		}
		set
		{
			showMode = value;
		}
	}

	[XmlAttribute]
	public bool ShowExpand
	{
		get
		{
			return showExpand;
		}
		set
		{
			showExpand = value;
		}
	}

	[XmlAttribute]
	public bool ShowToolbarItemsLabel
	{
		get
		{
			return showToolbarItemsLabel;
		}
		set
		{
			showToolbarItemsLabel = value;
		}
	}

	[XmlAttribute]
	public bool ShowDefaultRollup
	{
		get
		{
			return showDefaultRollup;
		}
		set
		{
			showDefaultRollup = value;
		}
	}

	[XmlAttribute]
	public bool ShowWorstChildRollup
	{
		get
		{
			return showWorstChildRollup;
		}
		set
		{
			showWorstChildRollup = value;
		}
	}

	[XmlAttribute]
	public bool ShowIndicatorCount
	{
		get
		{
			return showIndicatorCount;
		}
		set
		{
			showIndicatorCount = value;
		}
	}

	public virtual object Clone()
	{
		ToolbarOptions toolbarOptions = new ToolbarOptions();
		toolbarOptions.CopyFrom(this);
		return toolbarOptions;
	}

	public virtual void CopyFrom(ToolbarOptions options)
	{
		if (options == null)
		{
			throw new ArgumentException(ClientResources.GetString("Parameter_Null"), ClientResources.GetString("Toolbar_Options"));
		}
		showToolbar = options.showToolbar;
		showToolTips = options.showToolTips;
		showExpand = options.showExpand;
		showCollapse = options.showCollapse;
		showMode = options.showMode;
		showInlineText = options.showInlineText;
		showStatusFilter = options.showStatusFilter;
		showToolbarItemsLabel = options.showToolbarItemsLabel;
		showDefaultRollup = options.showDefaultRollup;
		showWorstChildRollup = options.showWorstChildRollup;
		showIndicatorCount = options.showIndicatorCount;
	}

	public virtual void Validate()
	{
	}

	public DiffCollection Diff(object oldValue)
	{
		if (!(oldValue is ToolbarOptions toolbarOptions))
		{
			throw new NotSupportedException();
		}
		string format = ClientResources.GetString("ConfiguredView_ToolbarOptions");
		DiffCollection diffCollection = new DiffCollection();
		if (toolbarOptions.showToolbar != showToolbar)
		{
			diffCollection.Add(new Diff(string.Format(CultureInfo.CurrentCulture, format, new object[1] { ClientResources.GetString("ConfiguredView_ToolbarOptions_ShowToolbar") }), Helper.BoolToString(toolbarOptions.showToolbar), Helper.BoolToString(showToolbar)));
		}
		if (toolbarOptions.showToolTips != showToolTips)
		{
			diffCollection.Add(new Diff(string.Format(CultureInfo.CurrentCulture, format, new object[1] { ClientResources.GetString("ConfiguredView_ToolbarOptions_ShowToolTips") }), Helper.BoolToString(toolbarOptions.showToolTips), Helper.BoolToString(showToolTips)));
		}
		if (toolbarOptions.showExpand != showExpand)
		{
			diffCollection.Add(new Diff(string.Format(CultureInfo.CurrentCulture, format, new object[1] { ClientResources.GetString("ConfiguredView_ToolbarOptions_ShowExpandButton") }), Helper.BoolToString(toolbarOptions.showExpand), Helper.BoolToString(showExpand)));
		}
		if (toolbarOptions.showCollapse != showCollapse)
		{
			diffCollection.Add(new Diff(string.Format(CultureInfo.CurrentCulture, format, new object[1] { ClientResources.GetString("ConfiguredView_ToolbarOptions_ShowCollapseButton") }), Helper.BoolToString(toolbarOptions.showCollapse), Helper.BoolToString(showCollapse)));
		}
		if (toolbarOptions.showMode != showMode)
		{
			diffCollection.Add(new Diff(string.Format(CultureInfo.CurrentCulture, format, new object[1] { ClientResources.GetString("ConfiguredView_ToolbarOptions_ShowModeButton") }), Helper.BoolToString(toolbarOptions.showMode), Helper.BoolToString(showMode)));
		}
		if (toolbarOptions.showStatusFilter != showStatusFilter)
		{
			diffCollection.Add(new Diff(string.Format(CultureInfo.CurrentCulture, format, new object[1] { ClientResources.GetString("ConfiguredView_ToolbarOptions_ShowStatusFilter") }), Helper.BoolToString(toolbarOptions.showStatusFilter), Helper.BoolToString(showStatusFilter)));
		}
		if (toolbarOptions.showInlineText != showInlineText)
		{
			diffCollection.Add(new Diff(string.Format(CultureInfo.CurrentCulture, format, new object[1] { ClientResources.GetString("ConfiguredView_ToolbarOptions_ShowInlineText") }), Helper.BoolToString(toolbarOptions.showInlineText), Helper.BoolToString(showInlineText)));
		}
		if (toolbarOptions.showToolbarItemsLabel != showToolbarItemsLabel)
		{
			diffCollection.Add(new Diff(string.Format(CultureInfo.CurrentCulture, format, new object[1] { ClientResources.GetString("ConfiguredView_ToolbarOptions_ShowToolbarItemsLabel") }), Helper.BoolToString(toolbarOptions.showToolbarItemsLabel), Helper.BoolToString(showToolbarItemsLabel)));
		}
		if (toolbarOptions.showDefaultRollup != showDefaultRollup)
		{
			diffCollection.Add(new Diff(string.Format(CultureInfo.CurrentCulture, format, new object[1] { ClientResources.GetString("ConfiguredView_ToolbarOptions_ShowDefaultRollup") }), Helper.BoolToString(toolbarOptions.showDefaultRollup), Helper.BoolToString(showDefaultRollup)));
		}
		if (toolbarOptions.showWorstChildRollup != showWorstChildRollup)
		{
			diffCollection.Add(new Diff(string.Format(CultureInfo.CurrentCulture, format, new object[1] { ClientResources.GetString("ConfiguredView_ToolbarOptions_ShowWorstChildRollup") }), Helper.BoolToString(toolbarOptions.showWorstChildRollup), Helper.BoolToString(showWorstChildRollup)));
		}
		if (toolbarOptions.showIndicatorCount != showIndicatorCount)
		{
			diffCollection.Add(new Diff(string.Format(CultureInfo.CurrentCulture, format, new object[1] { ClientResources.GetString("ConfiguredView_ToolbarOptions_ShowIndicatorCount") }), Helper.BoolToString(toolbarOptions.showIndicatorCount), Helper.BoolToString(showIndicatorCount)));
		}
		return diffCollection;
	}
}
