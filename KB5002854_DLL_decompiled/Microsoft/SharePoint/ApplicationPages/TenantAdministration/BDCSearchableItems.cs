using System;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.ApplicationPages.TenantAdministration;

public abstract class BDCSearchableItems : BDCItems
{
	protected TextBox searchTextBox;

	protected LinkButton clearButton;

	protected ImageButton searchButton;

	protected virtual string EmptyMessage => string.Empty;

	protected override void OnPreRender(EventArgs e)
	{
		base.OnPreRender(e);
		string text = "\r\n                    function SetFocus()\r\n                    {{                        \r\n                        var btnSearch = (document.getElementById(\"" + searchButton.ClientID + "\"));\r\n                        if (btnSearch != null) {\r\n                            btnSearch.focus();\r\n                        }\r\n                    }}\r\n                    SetFocus();\r\n";
		SPPageContentManager.RegisterStartupScript(((Control)(object)this).Page, ((Control)(object)this).Page.GetType(), "_startup", text);
	}

	public void SearchByName(object sender, EventArgs args)
	{
		((GridView)(object)itemsGridView).EmptyDataText = EmptyMessage;
		InitializeGridView();
		ConfigureRibbon();
		clearButton.Visible = true;
	}

	public void Clear(object sender, EventArgs args)
	{
		searchTextBox.Text = string.Empty;
		InitializeGridView();
		ConfigureRibbon();
		clearButton.Visible = false;
	}

	protected override void ConfigureRibbon()
	{
	}

	protected override void InitializeGridView()
	{
	}
}
