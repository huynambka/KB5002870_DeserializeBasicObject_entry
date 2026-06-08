using System.Web.UI;

namespace Microsoft.Office.InfoPath.Server.Controls.WebUI;

internal class UpdateRegion : Control
{
	private Control _contentTemplateContainer;

	private UpdatePanel _updatePanel;

	public Control ContentTemplateContainer => _contentTemplateContainer;

	public UpdatePanelUpdateMode UpdateMode
	{
		get
		{
			if (_updatePanel != null)
			{
				return _updatePanel.UpdateMode;
			}
			return UpdatePanelUpdateMode.Always;
		}
		set
		{
			if (_updatePanel != null)
			{
				_updatePanel.UpdateMode = value;
			}
		}
	}

	public UpdateRegion(bool useUpdatePanel)
	{
		Control child;
		if (useUpdatePanel)
		{
			child = (_updatePanel = new UpdatePanel());
			_contentTemplateContainer = _updatePanel.ContentTemplateContainer;
		}
		else
		{
			child = (_contentTemplateContainer = new Control());
		}
		Controls.Add(child);
	}

	protected override void Render(HtmlTextWriter writer)
	{
		if (_updatePanel == null)
		{
			writer.WriteLine("<div>");
		}
		base.Render(writer);
		if (_updatePanel == null)
		{
			writer.WriteLine("</div>");
		}
	}
}
