using System;
using System.Collections.Generic;
using System.Data;

namespace Microsoft.PerformancePoint.Scorecards.WebControls.Transforms;

internal class TransformerConditionalVisibilityPanel : TransformerTabControlPanel
{
	private readonly TransformerVisibilitySetSelector _visibilitySetSelector = new TransformerVisibilitySetSelector();

	public string ResourcePath
	{
		set
		{
			_visibilitySetSelector.ResourcePath = value;
		}
	}

	public string ProviderParameterName => _visibilitySetSelector.ProviderParameterName;

	public bool IsDefaultVisibility => _visibilitySetSelector.IsDefaultVisibility;

	public List<string> VisibilitySelections => _visibilitySetSelector.VisibilitySelections;

	public bool IsDefined => _visibilitySetSelector.IsDefined;

	public void Initialize(DataTable providerDataTable, string providerKeyColumn, string providerDisplayColumn, List<string> visibilitySelections, bool isDefaultVisibility)
	{
		_visibilitySetSelector.Initialize(providerDataTable, providerKeyColumn, providerDisplayColumn, visibilitySelections, isDefaultVisibility);
	}

	protected override void OnLoad(EventArgs e)
	{
		if (_visibilitySetSelector != null)
		{
			Controls.Add(_visibilitySetSelector);
		}
	}
}
