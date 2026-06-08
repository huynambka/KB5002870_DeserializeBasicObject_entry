using System;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.PerformancePoint.Scorecards.ServerCommon;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.PerformancePoint.Scorecards.WebControls.Transforms;

internal sealed class TransformerTabControlTabStripTab : CompositeControl
{
	private const string TransformerTabControlTabStripTabClass = "ms-biTTCTSTC";

	private const string TransformerTabControlTabStripTabSelectedClass = "ms-biTTCTSTCS";

	private const string TransformerTabControlTabStripButtonClass = "ms-biTTCTSBC";

	private const string TransformerTabControlTabStripSelectedButtonClass = "ms-biTTCTSBCS";

	private TransformerTabControlPanel _panel;

	private readonly LinkButton _linkButton = new LinkButton();

	private bool _isSelected;

	public EventHandler<EventArgs> Click;

	public bool IsSelected
	{
		set
		{
			_isSelected = value;
		}
	}

	public TransformerTabControlPanel Panel
	{
		get
		{
			return _panel;
		}
		set
		{
			_panel = value;
		}
	}

	public string Text
	{
		set
		{
			_linkButton.Text = SPHttpUtility.HtmlEncode(value);
		}
	}

	protected override void OnLoad(EventArgs e)
	{
		_linkButton.ID = "linkButton";
		_linkButton.Style.Add(HtmlTextWriterStyle.Position, "relative");
		if (!_isSelected)
		{
			_linkButton.Click += OnClick;
		}
		Controls.Add(_linkButton);
	}

	protected override void OnPreRender(EventArgs e)
	{
		if (ServerUrl.CompatibilityLevel == 14)
		{
			base.Style.Add(HtmlTextWriterStyle.PaddingLeft, "10px");
			base.Style.Add(HtmlTextWriterStyle.PaddingRight, "10px");
			base.Style.Add(HtmlTextWriterStyle.PaddingTop, "2px");
			base.Style.Add(HtmlTextWriterStyle.PaddingBottom, "2px");
			base.Style.Add(HtmlTextWriterStyle.Position, "relative");
		}
		else
		{
			CssClass = "ms-biTTCTSTC";
		}
		if (ServerUrl.CompatibilityLevel == 14)
		{
			_linkButton.Style.Add(HtmlTextWriterStyle.Color, "black");
			_linkButton.Style.Add(HtmlTextWriterStyle.TextDecoration, "none");
		}
		else
		{
			_linkButton.CssClass = "ms-biTTCTSBC";
		}
		if (_isSelected)
		{
			if (ServerUrl.CompatibilityLevel == 14)
			{
				base.Style[HtmlTextWriterStyle.BackgroundColor] = "white";
				base.Style.Add("border-left", "1px solid #909090");
				base.Style.Add("border-top", "1px solid #909090");
				base.Style.Add("border-right", "1px solid #909090");
				base.Style.Add("border-bottom", "1px solid #C6C6C6");
				_linkButton.Style[HtmlTextWriterStyle.Top] = "0px";
			}
			else
			{
				CssClass += " ms-biTTCTSTCS";
				_linkButton.CssClass += " ms-biTTCTSBCS";
			}
			base.Attributes.Remove("onmouseover");
			base.Attributes.Remove("onmouseout");
			return;
		}
		base.Attributes.Add("onmouseover", "this.style.backgroundImage='url(/_layouts/images/rtebnhov.gif)';");
		base.Attributes.Add("onmouseout", "this.style.backgroundImage='';");
		if (ServerUrl.CompatibilityLevel == 14)
		{
			base.Style[HtmlTextWriterStyle.BackgroundColor] = "transparent";
			base.Style.Remove("border-left");
			base.Style.Remove("border-top");
			base.Style.Remove("border-right");
			base.Style.Remove("border-bottom");
			_linkButton.Style[HtmlTextWriterStyle.Top] = "1px";
		}
		else
		{
			CssClass.Replace(" ms-biTTCTSTCS", "");
			CssClass.Replace("ms-biTTCTSTCS", "");
			_linkButton.CssClass.Replace(" ms-biTTCTSBCS", "");
			_linkButton.CssClass.Replace("ms-biTTCTSBCS", "");
		}
	}

	private void OnClick(object sender, EventArgs e)
	{
		if (Click != null)
		{
			Click(this, e);
		}
	}
}
