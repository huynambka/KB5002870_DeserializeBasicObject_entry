using System;
using System.Collections;
using System.Globalization;
using System.Security.Permissions;
using System.Text;
using System.Web;
using Microsoft.Office.Server.Infrastructure;
using Microsoft.Office.Server.Utilities;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.Portal.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
public class RichTextHighlightTextBox : TextEditor
{
	[Serializable]
	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public class Highlight
	{
		private const string STYLE_MOUSEOVER_DEFAULT = "color: #Ffffff ; background-color: #FF0000; text-decoration:underline;";

		private const string STYLE_DEFAULT = "Color: #FF0000; text-decoration:underline;";

		private const string PATTERN = "<span><span title=\"{0}\" \r\n                                            style=\"{1}\" \r\n                                            onmouseover=\"this.style.cssText='{2}';\" \r\n                                            onmouseout=\"this.style.cssText='{1}';\"\r\n                                            onclick=\"{3}\">{4}</span></span>";

		private string m_strText = string.Empty;

		private string m_strDisplayText = string.Empty;

		private string m_strDescription = string.Empty;

		private string m_strMouseOverStyle = "color: #Ffffff ; background-color: #FF0000; text-decoration:underline;";

		private string m_strStyle = "Color: #FF0000; text-decoration:underline;";

		private string m_strOnClickScript = string.Empty;

		private char m_chSeparator = ',';

		private bool m_fUseSeparator = true;

		public string Text
		{
			get
			{
				return m_strText;
			}
			set
			{
				m_strText = EnsureNotNull(value);
			}
		}

		public string DisplayText
		{
			get
			{
				return IfEmptyGetDefault(m_strDisplayText, m_strText);
			}
			set
			{
				m_strDisplayText = EnsureNotNull(value);
			}
		}

		public string Description
		{
			get
			{
				return IfEmptyGetDefault(m_strDescription, m_strText);
			}
			set
			{
				m_strDescription = EnsureNotNull(value);
			}
		}

		public string OnClickScript
		{
			get
			{
				return m_strOnClickScript;
			}
			set
			{
				m_strOnClickScript = EnsureNotNull(value);
			}
		}

		public string Style
		{
			get
			{
				return IfEmptyGetDefault(m_strStyle, "Color: #FF0000; text-decoration:underline;");
			}
			set
			{
				m_strStyle = EnsureNotNull(value);
			}
		}

		public string MouseOverStyle
		{
			get
			{
				return IfEmptyGetDefault(m_strMouseOverStyle, "color: #Ffffff ; background-color: #FF0000; text-decoration:underline;");
			}
			set
			{
				m_strMouseOverStyle = EnsureNotNull(value);
			}
		}

		public char Separator
		{
			get
			{
				return m_chSeparator;
			}
			set
			{
				m_chSeparator = value;
			}
		}

		public bool UseSeparator
		{
			get
			{
				return m_fUseSeparator;
			}
			set
			{
				m_fUseSeparator = value;
			}
		}

		public Highlight(string text, string displayText, string description, string style, string mouseOverStyle, string onClickScript, char separator, bool useSeparator)
		{
			Text = text;
			DisplayText = displayText;
			Description = description;
			Style = style;
			MouseOverStyle = mouseOverStyle;
			OnClickScript = onClickScript;
			Separator = separator;
			UseSeparator = useSeparator;
		}

		public string GetHighlightHtml()
		{
			string text = "window.parent." + GetScriptFunctionName(OnClickScript);
			return string.Format(CultureInfo.CurrentCulture, "<span><span title=\"{0}\" \r\n                                            style=\"{1}\" \r\n                                            onmouseover=\"this.style.cssText='{2}';\" \r\n                                            onmouseout=\"this.style.cssText='{1}';\"\r\n                                            onclick=\"{3}\">{4}</span></span>", HttpEncodingUtility.HtmlAttributeEncode(Description), HttpEncodingUtility.HtmlAttributeEncode(Style), HttpEncodingUtility.HtmlAttributeEncode(MouseOverStyle), (text.Length > 0) ? HttpEncodingUtility.HtmlAttributeEncode(SPHttpUtility.EcmaScriptStringLiteralEncode(text) + "(this);") : "", SPHttpUtility.HtmlEncode(DisplayText));
		}

		public string ApplyHighlight(string text)
		{
			if (text != null && text.Trim().Length > 0)
			{
				if (m_fUseSeparator)
				{
					StringBuilder stringBuilder = new StringBuilder();
					string[] array = text.Split(m_chSeparator);
					string[] array2 = array;
					foreach (string text2 in array2)
					{
						if (text2.Length != 0)
						{
							stringBuilder.Append(m_chSeparator + ((StringSupport.StringCompareInvariantCulture(text2, m_strText, ignoreCase: false) == 0) ? GetHighlightHtml() : text2));
						}
					}
					if (stringBuilder.Length > 0)
					{
						stringBuilder.Remove(0, 1);
					}
					text = stringBuilder.ToString();
				}
				else
				{
					text = text.Replace(m_strText, GetHighlightHtml());
				}
			}
			return text;
		}

		public string DeHighlight(string text)
		{
			if (text != null && text.Trim().Length > 0)
			{
				text = text.Replace(GetHighlightHtml(), m_strText);
			}
			return text;
		}

		private string EnsureNotNull(string strValue)
		{
			if (strValue == null)
			{
				strValue = string.Empty;
			}
			return strValue;
		}

		private string IfEmptyGetDefault(string strValue, string strDefault)
		{
			if (strValue == null || strValue.Trim().Length == 0)
			{
				return strDefault;
			}
			return strValue;
		}
	}

	public override bool SimpleTextOnly
	{
		set
		{
			throw new InvalidOperationException("RichDisplayOnly cannot be changed for SimpleTextOnlyEditor.");
		}
	}

	public string Text
	{
		get
		{
			return StripHighlightsAndHTML(base.EditableText);
		}
		set
		{
			ViewState["EditableText"] = ApplyHighlights(value);
		}
	}

	public ArrayList Highlights
	{
		get
		{
			return (ArrayList)ViewState["Highlights"];
		}
		set
		{
			if (value == null)
			{
				throw new ArgumentException(StringResourceManager.GetString((LocStringId)7065));
			}
			ViewState["Highlights"] = (ArrayList)value.Clone();
		}
	}

	protected ArrayList LastAppliedHighlights
	{
		get
		{
			return (ArrayList)ViewState["LastAppliedHighlights"];
		}
		set
		{
			ViewState["LastAppliedHighlights"] = (ArrayList)value.Clone();
		}
	}

	public RichTextHighlightTextBox()
	{
		m_fSimpleTextOnly = true;
		m_fDynamicHeightSizing = true;
	}

	private string CheckEmptyAndSetDefault(string strValueToCheck, string strDefault)
	{
		if (strValueToCheck == null || strValueToCheck.Trim().Length == 0)
		{
			return strDefault;
		}
		return strValueToCheck;
	}

	public void ApplyHighlights(ArrayList highlights)
	{
		if (highlights == null)
		{
			throw new ArgumentException(StringResourceManager.GetString((LocStringId)7065), "highlights");
		}
		Highlights = (ArrayList)highlights.Clone();
		ApplyHighlights();
	}

	public void ApplyHighlights()
	{
		ViewState["EditableText"] = ApplyHighlights(Text);
	}

	private string ApplyHighlights(string strText)
	{
		if (strText != null)
		{
			if (Highlights != null)
			{
				LastAppliedHighlights = (ArrayList)Highlights.Clone();
				for (int i = 0; i < Highlights.Count; i = checked(i + 1))
				{
					strText = ((Highlight)Highlights[i]).ApplyHighlight(strText);
					m_fReadOnly = true;
				}
			}
			if (!m_fReadOnly)
			{
				strText = SPHttpUtility.HtmlEncode(strText);
			}
		}
		return strText;
	}

	private string StripHighlightsAndHTML(string strHtml)
	{
		if (strHtml != null && LastAppliedHighlights != null)
		{
			for (int i = 0; i < LastAppliedHighlights.Count; i = checked(i + 1))
			{
				strHtml = ((Highlight)LastAppliedHighlights[i]).DeHighlight(strHtml);
			}
		}
		return SafeHtmlWrapper.StripHtmlToPlainText(strHtml);
	}

	private static string GetScriptFunctionName(string strOnClickScript)
	{
		string text = ((strOnClickScript == null) ? string.Empty : strOnClickScript.Trim());
		if (text.Length == 0)
		{
			return text;
		}
		checked
		{
			int num = text.ToLower(CultureInfo.InvariantCulture).IndexOf("function") + 8;
			if (num < 8)
			{
				return string.Empty;
			}
			int num2 = text.IndexOf('(', num);
			if (num2 < 0)
			{
				return string.Empty;
			}
			return text.Substring(num, num2 - num).Trim();
		}
	}

	protected override void OnPreRender(EventArgs ea)
	{
		base.OnPreRender(ea);
		if (Highlights == null)
		{
			return;
		}
		foreach (Highlight highlight in Highlights)
		{
			string scriptFunctionName = GetScriptFunctionName(highlight.OnClickScript);
			if (scriptFunctionName.Length > 0 && !SPPageContentManager.IsClientScriptBlockRegistered(Page, scriptFunctionName))
			{
				SPPageContentManager.RegisterClientScriptBlock(Page, GetType(), scriptFunctionName, highlight.OnClickScript);
			}
		}
	}
}
