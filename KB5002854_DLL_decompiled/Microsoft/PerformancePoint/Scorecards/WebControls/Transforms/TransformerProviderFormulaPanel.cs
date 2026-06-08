using System;
using System.Web.UI.WebControls;
using Microsoft.PerformancePoint.Scorecards.ServerCommon;

namespace Microsoft.PerformancePoint.Scorecards.WebControls.Transforms;

internal class TransformerProviderFormulaPanel : TransformerTabControlPanel
{
	private const string FillXnY = "ms-bitrans-filler";

	private const string Bordlerless = "ms-bitrans-borderless";

	private readonly TextBox _providerFormulaTextBox = new TextBox();

	public EventHandler<EventArgs> ProviderFormulaChanged;

	public string ProviderFormula
	{
		get
		{
			return _providerFormulaTextBox.Text;
		}
		set
		{
			_providerFormulaTextBox.Text = value;
		}
	}

	public bool IsEditingEnabled
	{
		set
		{
			_providerFormulaTextBox.Enabled = value;
		}
	}

	public TransformerProviderFormulaPanel()
	{
		_providerFormulaTextBox.AutoPostBack = true;
		_providerFormulaTextBox.ID = "providerFormulaTextBox";
		_providerFormulaTextBox.TextMode = TextBoxMode.MultiLine;
	}

	protected override void OnLoad(EventArgs e)
	{
		base.OnLoad(e);
		if (ProviderFormulaChanged != null)
		{
			_providerFormulaTextBox.TextChanged += ProviderFormulaChanged.Invoke;
		}
		Controls.Add(_providerFormulaTextBox);
	}

	protected override void OnPreRender(EventArgs e)
	{
		base.OnPreRender(e);
		if (ServerUrl.CompatibilityLevel == 14)
		{
			_providerFormulaTextBox.Width = new Unit(100.0, UnitType.Percentage);
			_providerFormulaTextBox.Height = new Unit(100.0, UnitType.Percentage);
			_providerFormulaTextBox.BorderStyle = BorderStyle.None;
		}
		else
		{
			_providerFormulaTextBox.CssClass += " ms-bitrans-filler ms-bitrans-borderless";
		}
	}
}
