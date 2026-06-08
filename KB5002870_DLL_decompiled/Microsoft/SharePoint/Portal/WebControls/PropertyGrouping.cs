using System;
using System.Text.RegularExpressions;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace Microsoft.SharePoint.Portal.WebControls;

internal class PropertyGrouping : WebControl, INamingContainer
{
	private PropertyTogglePanel panel;

	private string title;

	private bool expanded = true;

	public virtual string Title
	{
		get
		{
			return title;
		}
		set
		{
			title = value;
		}
	}

	public virtual bool Expanded
	{
		get
		{
			return expanded;
		}
		set
		{
			expanded = value;
		}
	}

	public new ControlCollection Controls
	{
		get
		{
			EnsureChildControls();
			return panel.Controls;
		}
	}

	protected override void CreateChildControls()
	{
		panel = new PropertyTogglePanel();
		panel.ID = Regex.Replace(string.IsNullOrEmpty(title) ? "empty" : title, "[\\W]", "_", RegexOptions.Multiline | RegexOptions.CultureInvariant);
		base.Controls.Add(panel);
	}

	protected override void OnPreRender(EventArgs e)
	{
		EnsureChildControls();
		panel.Title = title;
	}

	public override void RenderControl(HtmlTextWriter writer)
	{
		panel.RenderControl(writer);
	}
}
