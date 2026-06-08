using System.Globalization;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Portal.WebControls;

internal class EwrTreeNode : TreeNode
{
	internal enum EwrNodeType
	{
		Simple,
		All,
		Blanks
	}

	internal enum EwrNodeCheckState
	{
		NotChecked,
		Checked,
		Partial
	}

	private static class Utils
	{
		internal static string HtmlEncodeRemoveNewline(string value)
		{
			return HtmlEncodeWithSpaces(value, removeNewLines: true, string.Empty);
		}

		internal static string HtmlEncodeWithSpaces(string value, bool removeNewLines, string newlineReplacement)
		{
			if (string.IsNullOrEmpty(value))
			{
				return string.Empty;
			}
			string text = SPHttpUtility.HtmlEncode(value);
			text = text.Replace("  ", ' ' + "&nbsp;");
			text = text.Replace("\n", removeNewLines ? newlineReplacement : "<br/>");
			if (text.Length > 1 && text[0] == ' ')
			{
				text = "&nbsp;" + text.Substring(1);
			}
			return text;
		}
	}

	private int m_index;

	private int m_level;

	private EwrNodeType m_nodeType;

	private EwrNodeCheckState m_checkState;

	private bool m_calculatedMember;

	public new bool Checked => base.Checked;

	internal bool CalculatedMember
	{
		get
		{
			return m_calculatedMember;
		}
		set
		{
			m_calculatedMember = value;
		}
	}

	internal EwrNodeType NodeType
	{
		get
		{
			return m_nodeType;
		}
		set
		{
			m_nodeType = value;
		}
	}

	internal EwrNodeCheckState EwrChecked
	{
		get
		{
			return m_checkState;
		}
		set
		{
			m_checkState = value;
			base.Checked = m_checkState == EwrNodeCheckState.Checked || m_checkState == EwrNodeCheckState.Partial;
		}
	}

	internal EwrTreeNode(string text, int index, int level)
		: base(string.IsNullOrEmpty(text) ? "&nbsp;" : Utils.HtmlEncodeWithSpaces(text, removeNewLines: true, "&nbsp;"))
	{
		m_index = index;
		m_level = level;
		base.SelectAction = TreeNodeSelectAction.None;
	}

	internal EwrTreeNode(string text, string value, int index, int level, TreeNodeSelectAction action)
		: base(string.IsNullOrEmpty(text) ? "&nbsp;" : Utils.HtmlEncodeRemoveNewline(text), Utils.HtmlEncodeRemoveNewline(value))
	{
		m_index = index;
		m_level = level;
		base.SelectAction = action;
	}

	protected override void RenderPreText(HtmlTextWriter writer)
	{
		EwaHtmlElement ewaHtmlElement = new EwaHtmlElement("ewrtreenode");
		switch (NodeType)
		{
		case EwrNodeType.All:
			ewaHtmlElement.AddAttributeNoEncode("type", "All");
			break;
		case EwrNodeType.Blanks:
			ewaHtmlElement.AddAttributeNoEncode("type", "Blanks");
			break;
		}
		ewaHtmlElement.AddAttributeNoEncode("index", m_index.ToString(CultureInfo.InvariantCulture));
		ewaHtmlElement.AddAttributeNoEncode("level", m_level.ToString(CultureInfo.InvariantCulture));
		if (!string.IsNullOrEmpty(base.Value))
		{
			ewaHtmlElement.AddAttributeNoEncode("value", base.Value);
		}
		string value = "f";
		switch (EwrChecked)
		{
		case EwrNodeCheckState.Checked:
			value = "t";
			break;
		case EwrNodeCheckState.Partial:
			value = "p";
			break;
		case EwrNodeCheckState.NotChecked:
			value = "f";
			break;
		}
		ewaHtmlElement.AddAttributeNoEncode("checked", value);
		EwaHtmlElement ewaHtmlElement2 = new EwaHtmlElement("span");
		ewaHtmlElement2.AddAttributeNoEncode("ewr", "1");
		if (EwrChecked == EwrNodeCheckState.Partial)
		{
			ewaHtmlElement2.AddCssClass("ewr_node_partialcheck");
		}
		if (CalculatedMember)
		{
			ewaHtmlElement.AddAttributeNoEncode("cm", "true");
			ewaHtmlElement2.AddCssClass("ewr-autofilter-cm");
		}
		ewaHtmlElement.Write(writer);
		ewaHtmlElement2.WriteBeginTag(writer);
	}

	protected override void RenderPostText(HtmlTextWriter writer)
	{
		writer.Write("</span>");
	}
}
