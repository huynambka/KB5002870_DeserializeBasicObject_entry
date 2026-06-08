using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text;
using System.Web.UI;
using System.Web.UI.HtmlControls;

namespace Microsoft.SharePoint.Mobile.WebControls;

internal class MobileScriptManager
{
	private enum ScriptType
	{
		Unknown = -1,
		JavaScriptCodeBlock,
		JavaScriptExternalLink,
		NoScriptBlock
	}

	private sealed class ScriptObject
	{
		private string m_content = string.Empty;

		private ScriptType m_type = ScriptType.Unknown;

		public string Content
		{
			get
			{
				return m_content;
			}
			set
			{
				m_content = (string.IsNullOrWhiteSpace(value) ? string.Empty : value);
			}
		}

		public ScriptType Type
		{
			get
			{
				return m_type;
			}
			set
			{
				if (IsScriptType(value))
				{
					m_type = value;
				}
			}
		}
	}

	private List<ScriptObject> m_registeredJavaScriptList = new List<ScriptObject>();

	public void RegisterNoScriptBlock(string codeBlock)
	{
		RegisterScript(codeBlock, ScriptType.NoScriptBlock);
	}

	public void RegisterJavaScriptBlock(string codeBlock)
	{
		RegisterScript(codeBlock, ScriptType.JavaScriptCodeBlock);
	}

	public void RegisterJavaScriptExternalLink(string jsLink)
	{
		RegisterScript(jsLink, ScriptType.JavaScriptExternalLink);
	}

	private void RegisterScript(string content, ScriptType type)
	{
		if (!string.IsNullOrWhiteSpace(content) && IsScriptType(type))
		{
			ScriptObject scriptObject = new ScriptObject();
			scriptObject.Content = content;
			scriptObject.Type = type;
			m_registeredJavaScriptList.Add(scriptObject);
		}
	}

	public Control GetScriptContainer()
	{
		Control control = new Control();
		foreach (ScriptObject registeredJavaScript in m_registeredJavaScriptList)
		{
			if (IsScriptType(registeredJavaScript.Type) && !string.IsNullOrWhiteSpace(registeredJavaScript.Content))
			{
				HtmlGenericControl htmlGenericControl = null;
				switch (registeredJavaScript.Type)
				{
				case ScriptType.NoScriptBlock:
					htmlGenericControl = new HtmlGenericControl("noscript");
					htmlGenericControl.InnerHtml = registeredJavaScript.Content;
					break;
				case ScriptType.JavaScriptCodeBlock:
					htmlGenericControl = new HtmlGenericControl("script");
					htmlGenericControl.Attributes.Add("type", "text/javascript");
					htmlGenericControl.InnerHtml = registeredJavaScript.Content;
					break;
				case ScriptType.JavaScriptExternalLink:
					htmlGenericControl = new HtmlGenericControl("script");
					htmlGenericControl.Attributes.Add("type", "text/javascript");
					htmlGenericControl.Attributes.Add("src", registeredJavaScript.Content);
					break;
				}
				if (htmlGenericControl != null)
				{
					control.Controls.Add(htmlGenericControl);
				}
			}
		}
		m_registeredJavaScriptList.Clear();
		return control;
	}

	public string GetScriptString()
	{
		Control scriptContainer = GetScriptContainer();
		StringBuilder stringBuilder = new StringBuilder();
		scriptContainer.RenderControl(new HtmlTextWriter(new StringWriter(stringBuilder, CultureInfo.InvariantCulture)));
		return stringBuilder.ToString();
	}

	private static bool IsScriptType(ScriptType type)
	{
		switch (type)
		{
		case ScriptType.JavaScriptCodeBlock:
		case ScriptType.JavaScriptExternalLink:
		case ScriptType.NoScriptBlock:
			return true;
		default:
			return false;
		}
	}
}
