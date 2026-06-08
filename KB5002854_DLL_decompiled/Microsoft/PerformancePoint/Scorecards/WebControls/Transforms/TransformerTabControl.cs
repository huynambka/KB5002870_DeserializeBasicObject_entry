using System;
using System.Collections.Generic;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.PerformancePoint.Scorecards.ServerCommon;

namespace Microsoft.PerformancePoint.Scorecards.WebControls.Transforms;

internal sealed class TransformerTabControl : CompositeControl
{
	internal const string DarkBorder = "1px solid #909090";

	internal const string LightBorder = "1px solid #C6C6C6";

	internal const string BlueBorder = "1px solid #C4D6F9";

	internal const string DarkBorderClass = "ms-biDarkBorder";

	internal const string LightBorderClass = "ms-biLightBorder";

	internal const string BlueBorderClass = "ms-biBlueBorder";

	internal const string TransformerTabControlClass = "ms-biTTCC";

	internal const string TransformerTabControlTabStripHostClass = "ms-biTTCTSHC";

	internal const string TransformerTabControlTabPanelHostClass = "ms-biTTCTPHC";

	private readonly List<TransformerTabControlTabStripTab> _tabs = new List<TransformerTabControlTabStripTab>();

	private readonly Panel _tabPanelHost = new Panel();

	private readonly Panel _tabStripHost = new Panel();

	private string _currentTabId;

	private TransformerTabControlTabStripTab _currentTab;

	public EventHandler<EventArgs> SelectedTabChanged;

	public List<TransformerTabControlTabStripTab> Tabs => _tabs;

	protected override void LoadControlState(object savedState)
	{
		object[] array = (object[])savedState;
		base.LoadControlState(array[0]);
		_currentTabId = (string)array[1];
	}

	protected override object SaveControlState()
	{
		return new object[2]
		{
			base.SaveControlState(),
			(_currentTab == null) ? null : _currentTab.ID
		};
	}

	protected override void OnInit(EventArgs e)
	{
		if (Page != null)
		{
			Page.RegisterRequiresControlState(this);
		}
		base.OnInit(e);
	}

	protected override void OnLoad(EventArgs e)
	{
		if (ServerUrl.CompatibilityLevel == 14)
		{
			base.Style.Add(HtmlTextWriterStyle.MarginBottom, "1px");
			_tabStripHost.Width = new Unit(550.0, UnitType.Pixel);
			_tabStripHost.Wrap = false;
			_tabStripHost.Style.Add(HtmlTextWriterStyle.BackgroundImage, "url(/_layouts/images/listheadergrad.gif)");
			_tabStripHost.Style.Add("background-repeat", "repeat-x");
			_tabStripHost.Style.Add(HtmlTextWriterStyle.PaddingTop, "2px");
			_tabStripHost.Style.Add(HtmlTextWriterStyle.PaddingLeft, "0px");
			_tabStripHost.Style.Add(HtmlTextWriterStyle.PaddingRight, "0px");
			_tabStripHost.Style.Add(HtmlTextWriterStyle.PaddingBottom, "2px");
			_tabStripHost.Style.Add("border-left", "1px solid #C4D6F9");
			_tabStripHost.Style.Add("border-right", "1px solid #C4D6F9");
			_tabStripHost.Style.Add("border-top", "1px solid #C4D6F9");
			_tabStripHost.Style.Add("border-bottom", "1px solid #909090");
		}
		else
		{
			CssClass = "ms-biTTCC";
			_tabStripHost.CssClass = "ms-biTTCTSHC";
		}
		foreach (TransformerTabControlTabStripTab tab in _tabs)
		{
			if (!string.IsNullOrEmpty(_currentTabId) && tab.ID == _currentTabId)
			{
				_currentTab = tab;
				tab.IsSelected = true;
			}
			tab.Click = (EventHandler<EventArgs>)Delegate.Combine(tab.Click, new EventHandler<EventArgs>(OnTabSelected));
			_tabStripHost.Controls.Add(tab);
		}
		Controls.Add(_tabStripHost);
		if (ServerUrl.CompatibilityLevel == 14)
		{
			_tabPanelHost.Width = new Unit(550.0, UnitType.Pixel);
			_tabPanelHost.Height = new Unit(80.0, UnitType.Percentage);
			_tabPanelHost.Style.Add("border-left", "1px solid #909090");
			_tabPanelHost.Style.Add("border-right", "1px solid #909090");
			_tabPanelHost.Style.Add("border-bottom", "1px solid #909090");
		}
		else
		{
			_tabPanelHost.CssClass = "ms-biTTCTPHC";
		}
		Controls.Add(_tabPanelHost);
		if (_currentTab == null && _tabs.Count > 0)
		{
			(_currentTab = _tabs[0]).IsSelected = true;
		}
		if (_currentTab != null)
		{
			_tabPanelHost.Controls.Add(_currentTab.Panel);
		}
	}

	private void OnTabSelected(object sender, EventArgs e)
	{
		if (sender is TransformerTabControlTabStripTab transformerTabControlTabStripTab)
		{
			transformerTabControlTabStripTab.IsSelected = true;
			if (_currentTab != null)
			{
				_currentTab.IsSelected = false;
			}
			_currentTab = transformerTabControlTabStripTab;
			if (_tabPanelHost.Controls.Count > 0)
			{
				_tabPanelHost.Controls.Clear();
			}
			_tabPanelHost.Controls.Add(transformerTabControlTabStripTab.Panel);
		}
		if (SelectedTabChanged != null)
		{
			SelectedTabChanged(this, e);
		}
	}
}
