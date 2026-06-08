using System;
using System.Web.UI.WebControls;
using Microsoft.Office.Server.Internal.Resources;
using Microsoft.Office.Server.WebControls;

namespace Microsoft.SharePoint.Portal.WebControls;

internal class MultipleValueHandlingEditor : FilterPropertyEditorControl<ContextFilterWebPart>
{
	private RadioButton sendFirst;

	private RadioButton sendAll;

	private RadioButton combineThem;

	private TextBox valueSeparator;

	public MultipleValueHandlingEditor()
		: base(LocStringId.Filters_MultipleValueHandlingLabel)
	{
		base.DisableWhenConnected = true;
	}

	protected override void CreateChildControls()
	{
		RadioButtonGroup radioButtonGroup = new RadioButtonGroup(ClientID + "MultiValueHandlingGroup");
		sendFirst = radioButtonGroup.CreateButton();
		sendAll = radioButtonGroup.CreateButton();
		combineThem = radioButtonGroup.CreateButton();
		valueSeparator = new TextBox();
		valueSeparator.ID = "ValueSeparator";
		valueSeparator.Columns = 4;
		TableBuilder tableBuilder = new TableBuilder();
		tableBuilder.VerticalAlign = VerticalAlign.Top;
		tableBuilder.AddRow(sendFirst, LocStringId.Filters_MultipleValueHandling_SendFirst);
		tableBuilder.AddRow(sendAll, LocStringId.Filters_MultipleValueHandling_SendAll);
		tableBuilder.AddRow(combineThem, new object[4]
		{
			LocStringId.Filters_MultipleValueHandling_CombineThem,
			"<br/>",
			LocStringId.Filters_MultipleValueHandling_SeparateWith,
			valueSeparator
		});
		Controls.Add(tableBuilder.Table);
		base.CreateChildControls();
	}

	public override void ApplyChanges()
	{
		base.ApplyChanges();
		EnsureChildControls();
		if (sendFirst.Checked)
		{
			base.AssociatedWebPart.MultipleValueHandling = FilterMultipleValueHandling.SendFirst;
		}
		else if (sendAll.Checked)
		{
			base.AssociatedWebPart.MultipleValueHandling = FilterMultipleValueHandling.SendAll;
		}
		else if (combineThem.Checked)
		{
			base.AssociatedWebPart.MultipleValueHandling = FilterMultipleValueHandling.Combine;
		}
		base.AssociatedWebPart.ValueSeparator = valueSeparator.Text;
	}

	public override void SyncChanges()
	{
		EnsureChildControls();
		FilterMultipleValueHandling multipleValueHandling = base.AssociatedWebPart.MultipleValueHandling;
		sendFirst.Checked = multipleValueHandling == FilterMultipleValueHandling.SendFirst;
		sendAll.Checked = multipleValueHandling == FilterMultipleValueHandling.SendAll;
		sendAll.Enabled = !base.AssociatedWebPart.FilterConnectedToNonAdvancedConsumer;
		combineThem.Checked = multipleValueHandling == FilterMultipleValueHandling.Combine;
		valueSeparator.Text = base.AssociatedWebPart.ValueSeparator;
		valueSeparator.Enabled = combineThem.Checked;
	}

	protected override void OnPreRender(EventArgs e)
	{
		EnsureChildControls();
		string text = "document.getElementById('" + valueSeparator.ClientID + "').disabled = ";
		sendFirst.Attributes.Add("onclick", text + "true");
		sendAll.Attributes.Add("onclick", text + "true");
		combineThem.Attributes.Add("onclick", text + "false");
		base.OnPreRender(e);
	}
}
