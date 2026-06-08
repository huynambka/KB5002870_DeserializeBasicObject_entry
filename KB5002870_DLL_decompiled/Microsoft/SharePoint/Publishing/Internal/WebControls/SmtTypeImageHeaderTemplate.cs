using System;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Publishing.Internal.WebControls;

[ToolboxData("<{0}:SmtTypeImageHeaderTemplate runat=server></{0}:SmtTypeImageHeaderTemplate>")]
internal sealed class SmtTypeImageHeaderTemplate : ITemplate
{
	private const string DefaultLabelText = "????";

	private string textValue;

	internal string Text
	{
		get
		{
			if (!string.IsNullOrEmpty(textValue))
			{
				return textValue;
			}
			return "????";
		}
		set
		{
			textValue = value;
		}
	}

	void ITemplate.InstantiateIn(Control container)
	{
		Label label = new Label();
		label.DataBinding += Label_BindData;
		container.Controls.Add(label);
	}

	private void Label_BindData(object sender, EventArgs e)
	{
		Label label = (Label)sender;
		label.Text = SPHttpUtility.NoEncode(Text);
	}
}
