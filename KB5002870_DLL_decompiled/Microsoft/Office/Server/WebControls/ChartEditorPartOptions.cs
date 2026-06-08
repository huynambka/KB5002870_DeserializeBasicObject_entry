using System;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using Microsoft.Office.Server.Internal.Charting.WebParts.Resources;

namespace Microsoft.Office.Server.WebControls;

internal class ChartEditorPartOptions : ChartToolPartBase
{
	private Table table;

	private CheckBox checkBoxShowDebugInfo;

	private CheckBox checkBoxDataBind;

	public ChartEditorPartOptions()
	{
		Title = GlobalResources.Options;
		ChromeState = PartChromeState.Normal;
	}

	protected override void OnInit(EventArgs e)
	{
		base.OnInit(e);
		try
		{
			checkBoxShowDebugInfo = new CheckBox();
			checkBoxDataBind = new CheckBox();
			checkBoxDataBind.AutoPostBack = true;
			checkBoxShowDebugInfo.ID = "checkBoxShowDebugInfo";
			checkBoxDataBind.ID = "checkBoxDataBind";
			new Unit(150);
			table = new Table();
			ChartToolPartBase.AddPropertyCheckBox(table, GlobalResources.ShowDebugInfo, checkBoxShowDebugInfo);
			ChartToolPartBase.AddPropertyCheckBox(table, GlobalResources.DataBind, checkBoxDataBind);
			Controls.Add(table);
		}
		catch (Exception exception)
		{
			base.ChartWebPart.ErrorSummary.AddException(exception);
		}
	}

	public override void SyncChanges()
	{
		LoadData();
	}

	private void LoadData()
	{
		checkBoxShowDebugInfo.Checked = base.ChartWebPart.ShowDebugInfoRuntime;
		checkBoxDataBind.Checked = base.ChartWebPart.BindToDataDesignMode;
	}

	public override bool ApplyChanges()
	{
		ApplyChanges(base.ChartWebPart);
		return true;
	}

	internal void ApplyChanges(ChartWebPart chartWebPart)
	{
		chartWebPart.ShowDebugInfoRuntime = checkBoxShowDebugInfo.Checked;
		chartWebPart.BindToDataDesignMode = checkBoxDataBind.Checked;
	}
}
