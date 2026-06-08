using System;
using System.Web.UI;
using System.Web.UI.WebControls.WebParts;

namespace Microsoft.SharePoint.WebPartPages;

[Serializable]
internal class SPEditorChromeEditorPartSettings
{
	[NonSerialized]
	private EditorPart m_editorPart;

	private string m_title;

	private string m_clientID;

	private PartChromeType m_chromeType;

	private bool m_useDefaultStyles;

	private bool m_allowMinimize;

	private PartChromeState m_chromeState;

	private string m_renderHtml;

	internal string Title => m_title;

	internal string ClientID => m_clientID;

	internal PartChromeType ChromeType => m_chromeType;

	internal PartChromeState ChromeState => m_chromeState;

	internal bool UseDefaultStyles => m_useDefaultStyles;

	internal bool AllowMinimize => m_allowMinimize;

	internal SPEditorChromeEditorPartSettings()
	{
		m_useDefaultStyles = true;
		m_allowMinimize = true;
	}

	internal SPEditorChromeEditorPartSettings(EditorPart editorPart)
		: this()
	{
		m_editorPart = editorPart;
		m_title = editorPart.Title;
		m_clientID = editorPart.ClientID;
		m_chromeType = editorPart.ChromeType;
		m_chromeState = editorPart.ChromeState;
		if (editorPart is ToolPart toolPart)
		{
			m_useDefaultStyles = toolPart.UseDefaultStyles;
			m_allowMinimize = toolPart.AllowMinimize;
		}
	}

	internal void SetRenderHtml(string renderHtml)
	{
		m_renderHtml = renderHtml;
	}

	internal void RenderControl(HtmlTextWriter writer)
	{
		if (m_renderHtml != null)
		{
			writer.Write(m_renderHtml);
		}
		else if (m_editorPart != null)
		{
			m_editorPart.RenderControl(writer);
		}
	}
}
