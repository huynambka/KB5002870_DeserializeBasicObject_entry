using System.Security.Permissions;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Publishing.Internal.WebControls;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class ComponentSnippetControl : ComponentControl
{
	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void CreateChildControls()
	{
		TextBox textBox = new TextBox();
		textBox.ID = "ComponentSnippetTextBox";
		textBox.CssClass = "ms-snippet-textbox";
		textBox.ClientIDMode = ClientIDMode.Static;
		textBox.TextMode = TextBoxMode.MultiLine;
		textBox.Wrap = true;
		textBox.Rows = 10;
		textBox.Columns = 50;
		textBox.ReadOnly = true;
		textBox.Text = base.Component.Snippet;
		Controls.Add(textBox);
		Controls.Add(CreateCopyButtonControl());
	}

	internal static Control CreateCopyButtonControl()
	{
		HtmlControl htmlControl = new HtmlGenericControl("div");
		htmlControl.Attributes.Add("id", "MsCopyButtonDiv");
		htmlControl.Attributes.Add("style", "display: none;");
		Button button = new Button();
		button.CssClass = "ms-copy-button";
		button.Text = Resources.GetString("HtmlDesignSnippetCopyButtonText");
		button.ToolTip = Resources.GetString("HtmlDesignSnippetCopyButtonToolTipText");
		button.Attributes.Add("onclick", "Pub.HtmlDesign.HtmlDesignGridView.msCopySnippetToClipboard();return false;");
		button.UseSubmitBehavior = false;
		htmlControl.Controls.Add(button);
		return htmlControl;
	}
}
